using System;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;

class Crimson {
 const string E="\x1b[";
 [DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int id);
 [DllImport("kernel32.dll")] static extern bool GetConsoleMode(IntPtr h,out uint mode);
 [DllImport("kernel32.dll")] static extern bool SetConsoleMode(IntPtr h,uint mode);
 [DllImport("kernel32.dll")] static extern bool GetNumberOfConsoleInputEvents(IntPtr h,out uint count);
 [DllImport("kernel32.dll")] static extern bool ReadConsoleInputW(IntPtr h,[Out] Event[] records,uint count,out uint used);
 [StructLayout(LayoutKind.Explicit,Size=20)]
 struct Event {
  [FieldOffset(0)] public ushort type;
  [FieldOffset(4)] public int down;
  [FieldOffset(10)] public ushort key;
  [FieldOffset(4)] public short x;
  [FieldOffset(6)] public short y;
  [FieldOffset(8)] public uint buttons;
  [FieldOffset(16)] public uint flags;
 }
 static IntPtr input=GetStdHandle(-10),output=GetStdHandle(-11);
 static Event[] events=new Event[128];
 static bool paused,hud=true,help,dirty=true;
 static volatile bool quit;
 static double gx,gy,mx,my,lastMove=-10,blinkAt=-2,time;
 static int cols,rows,fps;
 static void Poll(){
  uint count,used;
  if(!GetNumberOfConsoleInputEvents(input,out count)||count==0)return;
  if(!ReadConsoleInputW(input,events,Math.Min(128u,count),out used))return;
  for(int k=0;k<used;k++){
   Event e=events[k];
   if(e.type==2){
    mx=.36*(2*(e.x+.5)/cols-1);my=.153*(2*(e.y+.5)/rows-1);lastMove=time;
    if(e.flags==0&&(e.buttons&1)!=0)blinkAt=time+.125;
   }
   if(e.type!=1||e.down==0)continue;
   dirty=true;
   if(e.key>=49&&e.key<=53){Select(e.key-49);continue;}
   switch(e.key){
    case 37:Select((design+4)%5);break;
    case 39:Select((design+1)%5);break;
    case 71:gallery=!gallery;next=time+14;break;
    case 27: if(help)help=false;else quit=true;break;
    case 81:quit=true;break;
    case 32:paused=!paused;break;
    case 66:blinkAt=time+.125;break;
    case 72:hud=!hud;break;
    case 112:help=!help;break;
   }
  }
 }
 static Random rng=new Random(1347);
 static double rand(){return rng.NextDouble();}
 static double[] noise=new double[65536];
 static double clamp(double x){return Math.Max(0,Math.Min(1,x));}
 static double smooth(double x){x=clamp(x);return x*x*(3-2*x);}
 static double mix(double a,double b,double f){return a+(b-a)*f;}
 static double n(double x,double y){
  int a=(int)Math.Floor(x),b=(int)Math.Floor(y),i=a+256*b;
  return mix(mix(noise[i&65535],noise[(i+1)&65535],x-a),mix(noise[(i+256)&65535],noise[(i+257)&65535],x-a),y-b);
 }
 static double blink(double t){return smooth((t+.125)/.125)*(1-smooth((t-.015)/.195));}
 static string[] colors=new string[32];
 static string[] glyphs={" .:.",".:-'","~+;:","rvx+","3zo2","Se5a","&8#$","@MW%"};
 static string Ink(int r,int g,int b){return E+"38;2;"+r+";"+g+";"+b+"m";}
 static readonly string[] names={"CRIMSON EYE","BLUE TIDE","BASILISK","STARFALL","CLOCKWORK"};
 static int design=1;
 static bool gallery;
 static double next;
 static void Select(int id){
  design=id;gallery=false;Palette();
 }
 static void Init(){
  for(int i=0;i<noise.Length;i++)noise[i]=rand();
  Palette();
 }
 static void Palette(){
  int[,] pal={{0,0,0},{115,5,3},{197,12,5},{252,27,9},{255,50,12},{255,126,37},{255,192,87},{255,248,184}};
  if(design==1)pal=new int[,]{{0,0,0},{6,28,110},{10,68,186},{19,119,255},{25,183,255},{72,231,255},{161,247,255},{244,255,255}};
  if(design==2)pal=new int[,]{{0,0,0},{2,61,46},{0,117,78},{9,172,78},{64,227,75},{165,246,48},{241,255,94},{255,255,205}};
  if(design==3)pal=new int[,]{{0,0,0},{55,8,90},{96,20,167},{145,48,237},{194,88,255},{255,113,214},{255,181,232},{255,247,253}};
  if(design==4)pal=new int[,]{{0,0,0},{86,38,8},{155,66,8},{214,102,13},{255,158,24},{255,200,64},{255,224,132},{255,252,226}};
  accent=Ink(pal[5,0],pal[5,1],pal[5,2]);
  white=Ink(pal[7,0],pal[7,1],pal[7,2]);
  for(int i=0;i<32;i++){
   double t=i*7.0/31;int j=Math.Min(6,(int)t);
   Func<int,int> c=k=>(int)mix(pal[j,k],pal[j+1,k],t-j);
   colors[i]=Ink(c(0),c(1),c(2))+E+"48;2;"+(int)(c(0)*.26)+";"+(int)(c(1)*.18)+";"+(int)(c(2)*.14)+"m";
  }
 }
 static StringBuilder frame=new StringBuilder(131072);
 static string black=E+"0;48;2;0;0;0m",accent=Ink(255,60,30),white=Ink(255,222,193);
 static void Label(int row,string left,string right){
  int gap=cols-4-left.Length-right.Length;
  if(gap<1){right="";gap=Math.Max(0,cols-4-left.Length);}
  frame.Append(E).Append(row).Append(";1H").Append(black).Append("  ").Append(white)
   .Append(left.Substring(0,Math.Min(left.Length,cols-4))).Append(' ',gap).Append(accent).Append(right).Append(E+"K");
 }
 // Motion keyframes and intensity field shared with the browser edition.
 static double[][] path={new double[]{0,0,0,.51},new double[]{.56,-.11,.115,.5},new double[]{1.16,-.317,.095,.47},new double[]{1.63,-.26,.08,.42},new double[]{1.97,.23,-.094,.49},new double[]{2.65,.255,-.065,.42},new double[]{3.1,.24,-.05,.17},new double[]{3.64,.225,-.04,.23},new double[]{4.13,.13,0,.25},new double[]{5.3,.11,.015,.42},new double[]{6.4,.025,-.025,.55},new double[]{7.2,-.04,-.05,.53},new double[]{7.93,-.045,-.06,.53},new double[]{8.29,-.225,.02,.47},new double[]{8.96,-.255,.02,.49},new double[]{9.36,.255,.035,.56},new double[]{10.23,.31,.06,.56},new double[]{10.79,.265,.025,.5},new double[]{11.3,.238,-.045,.395},new double[]{12.45,.138,-.06,.48},new double[]{13.2,.117,-.038,.52},new double[]{14,0,0,.51}};

 static string Draw(double dt){
  frame.Clear();
  if(gallery&&time>=next){design=(design+1)%5;Palette();next+=14;}
  double scale=Math.Min(cols*.419,Math.Max(1,rows-4)*1.51);
  double t=time%14;
  int index=1;while(path[index][0]<=t)index++;
  double[] a=path[index-1],b=path[index];
  double f=smooth((t-a[0])/(b[0]-a[0]));
  bool auto=time-lastMove>3;double speed=1-Math.Exp(-dt*15);

 gx=mix(gx,auto?mix(a[1],b[1],f):mx,speed);gy=mix(gy,auto?mix(a[2],b[2],f):my,speed);
 double ix=gx+.004*Math.Sin(time*4),iy=gy+.004*Math.Sin(time*3),p=mix(a[3],b[3],f)+.008*Math.Sin(8*time);
 double slit=smooth((t-8.02)*6)*smooth((11.21-t)*4),flash=smooth((t-4)*.68)*smooth((7.5-t)*.8),
 glitch=Math.Max(0,Math.Max(1-Math.Abs(t-8.17)*6,1-Math.Abs(t-11.04)*8));
 double shut=Math.Max(blink(t-.5),Math.Max(blink(t-11.63),blink(time-blinkAt))),wide=.042*flash+.055*slit;

 if(design!=0){glitch=0;slit=0;wide=.02*flash;}
 if(gallery)shut=Math.Max(shut,Math.Max(blink(time-next),blink(time-next+14)));
 double turn=time*.58;
 for(int j=hud?1:0;j<rows-(hud?1:0);j++){
  frame.Append(E).Append(j+1).Append(";1H").Append(black);
  double y=(2.0*j+1-rows)/scale;
  int prev=-1;
  double shift=glitch*(rand()<.16?(rand()-.5)*scale*.34:0);
  for(int i=0;i<cols-1;i++){
   double x=(i+.5-cols*.5-shift)/scale,arch=Math.Max(0,1-x*x);
   double top=-.317*Math.Pow(arch,.91)-.029*x+.023*Math.Sin(4*x),bottom=.238*Math.Pow(arch,.85)-.029*x+.018*Math.Sin(3*x+.6);
   if(design==1){top=-.37*Math.Pow(arch,.75);bottom=.30*Math.Pow(arch,.77);}
   if(design==2){top=-.225*arch-.156*Math.Abs(x);bottom=.22*arch-.156*Math.Abs(x);}
   if(design==3){top=-.34*arch-.06*x;bottom=.34*arch-.06*x;}
   if(design==4){top=-.36*Math.Sqrt(arch);bottom=-top;}
   int id=j*cols+i;
   double rnd=noise[id&65535],grain=n(x*28,y*42),rough=n(x*9,y*14);
   double lo=bottom+(wide*.7-shut*.095+iy*.14)*arch,hi=mix(top+(iy*.29-wide)*arch,lo,shut);
   double u=y-hi,l=lo-y,v=0;
   if(arch>0&&u>0&&l>0){
    double dx=x-ix,dy=y-iy,r=Math.Sqrt((dx*dx*(1+ix*ix*2.7)+dy*dy))/.455;
    double edge=Math.Min(u*1.95,l*3.4),light=clamp(edge*3+.19);
    if(design==1)r*=1.13;
    if(design==3)r*=1.2;
    if(design==4)r*=1.25;
    if(design!=0){
     double a0=Math.Atan2(dy,dx);
     double rim=Math.Abs(r-1);
     if(design==1){
      // Refracted bands and fine radial filaments around a breathing pupil.
      double wave=Math.Sin(13*r-3*time+2*Math.Sin(6*a0+turn));
      double rays=n(a0*32+wave*.7,6*r-time*.22);
      double radius=.27+p*.3;
      v=r>1?(.72+.17*rough-.19*Math.Abs(x)+.09*Math.Sin(y*32+rough*5+turn))*light:
        (.19+.59*rays+.11*wave+.26*clamp(1-Math.Abs(r-radius-.06)*10))*(.65+.35*light);
      if(r<radius)v=0;
      if(rim<.055)v=.11;
      if((dx+.13)*(dx+.13)+(dy+.126)*(dy+.126)<.0034||(dx+.053)*(dx+.053)+(dy+.17)*(dy+.17)<.00075)v=1;
     }else if(design==2){
      // Overlapping scales and a tapered vertical pupil.
      double scales=Math.Cos(57*x+3*Math.Sin(35*y))*Math.Cos(44*y);
      double slitDist=Math.Abs(dx)/(.027+.12*p)+Math.Pow(dy/.265,2);
      v=r>1?(.26+.19*scales+.22*rough)*light:
        (.26+.39*n(a0*22,r*9)+.25*(1-r)+.19*scales)*light;
      if(slitDist<1)v=0;
      else if(slitDist<1.38)v=.98;
      if(Math.Abs(dx+.12+dy*.42)<.016&&dy<-.03&&dy>-.145)v=1;
     }else if(design==3){
      // Spiral nebula with a four-point star aperture.
      double arm=.5+.5*Math.Cos(4*a0+10*r-3*turn);
      v=r>1?(.105+.25*rough)*light:.24+.29*arm+.22*grain;
      if(rim<.053)v=.82;
      double star=r/(.27+p*.21+.4*Math.Pow(Math.Cos(2*a0+turn*.42),8));
      if(star<1)v=0;
      else if(star<1.16)v=1;
      if(r>1&&rnd>.95)v=.75+.25*Math.Sin(time*4+id);
     }else{
      // Counter-rotating engraved rings and hexagonal aperture.
      double teeth=Math.Cos(24*(a0+turn*.35));
      double hex=r*Math.Cos((a0+turn+10*Math.PI)%(Math.PI/3)-Math.PI/6);
      v=r>1?.12+.25*grain:.26+.12*grain;
      if(rim<.064||Math.Abs(r-.69)<.042)v=.94;
      if(r>.73&&r<.93)v=teeth>0?.77:.12;
      if(r<.63)v=Math.Cos(6*a0+6*turn+5*r)>.35?.73:.45;
      if(hex<.19+p*.32)v=0;
      if(r>1&&(Math.Abs(dy)<.023||Math.Abs(dx)<.015))v=.84;
      v*=.55+.45*light;
     }
    }else{
    if(r>1){
     double vein=Math.Abs(Math.Sin(y*21+x*4+rough*2.6+Math.Sin(x*15+y*6)*.72));
     v=(.52+.35*Math.Exp(-(Math.Pow(x+.4,2))*7)+.16*rough-.2*x*x-.3*Math.Max(0,1-vein*4))*light;
     v*=.39+.61*smooth((r-1)*6);
     if(slit>0)v+=slit*(rough-.45)*.55;
    }else{
     double angle=Math.Atan2(dy,dx),q=angle*25+Math.Sin(r*9+angle*5)*.24,
     fiber=n(q,r*4),fine=n(q*3,r*9),gap=smooth((fiber+.36*fine-.62)*9)*smooth((r-p-.03)*3.3);
     v=mix(.44+.16*fine+.085*grain-.5*gap-.21*smooth((r-.91)*12),.55+.035*grain,slit);
     v*=.7+.3*light;
     v+=flash*.12;
     double pupil=mix(r/p,Math.Abs(dx)/.042+Math.Pow(dy/.227,2),slit);
     if(pupil<1)v=flash*.54*smooth((.31-r)*5)*(rnd+.35);
     if(pupil<1&&slit<.4&&(Math.Pow(dx-.105,2)+Math.Pow(dy+.064,2))<.00034)v=.79;
    }
    double sx=dx*.21+x*.79+.183+.15*y,sy=y+.133-.028*x;
    if(Math.Abs(sx)<.081&&Math.Abs(sy)<.071&&u>.021){
     v=(Math.Abs(sx)<.006||Math.Abs(sy)<.007)?.48:1.08-.15*slit;
    }
    }
    if(l<.012)v*=.23;
   }else{
    bool upper=u<=0;double dist=upper?-u:l*-1;
    double size=Math.Sqrt(arch),curl=x*(upper?-1.17:.66),hair=n((x+curl*dist+Math.Sin(x*9)*dist*.27)*88,dist*4);
    double z=dist+(rough-.5)*.034,band=upper?.105*size+.015:.054*size;
    double spread=upper?.087*size+.217*shut*arch:.076*size+.071*flash;
    double shade=clamp(1-Math.Abs(z-band)/(spread+.001));
    v=Math.Pow(shade,.72)*(.375+.16*grain+.115*rough)*size;
    if(upper){
     v*=smooth((dist-.043*size)*22);
     if(hair>.57&&dist<(.09+.2*(hair-.57))*size)v*=.08;
     if(hair>.69&&dist>.155*size)v+=.3*size*smooth((.29*size-dist)*18);
    }else{
     v*=.89;
     if(hair>.69)v*=.34;
     v+=.31*Math.Max(0,1-Math.Abs(z-.183*arch)*14)*arch*rough;
    }
    v+=(rnd-.55)*.17*Math.Max(0,1-dist*3.6)*size;
    if(design==2)v*=.8+.41*Math.Cos(48*x+3*Math.Sin(37*y));
    if(design==3&&rnd>.989&&Math.Abs(y)<.59&&Math.Abs(x)<1.07)v=.46+.36*Math.Sin(3*time+id);
    if(design==4)v=arch>0&&dist<.17?(dist<.036?.78:dist<.08?.13:dist<.12?.41:.19)*size:0;
    if(slit>0&&rnd>.989)v+=slit*.48*clamp((1.2-Math.Abs(x)) *4);
   }
   


   int level=v<.055?0:Math.Min(31,(int)(v*(29+5*rnd)));
   if(prev!=level){frame.Append(level==0?black:colors[level]);prev=level;}
   frame.Append(level==0?' ':glyphs[Math.Min(7,(level+2)/4)][(int)(rnd*60+time*2)&3]);
  }
  frame.Append(black).Append(E+"K");
 }
 if(hud){
  Label(1,"VOID  0"+(design+1)+"  "+names[design]+(gallery?"   / GALLERY":""),paused?"PAUSED":auto?"AUTOPILOT":"MOUSE");
  Label(rows,"1-5 EYES   < > NEXT   G GALLERY   "+fps+" FPS","F1 HELP   H HUD   Q EXIT");
 }
 if(help){
  Label(rows/2-2,"1 Crimson  2 Blue Tide  3 Basilisk","4 Starfall  5 Clockwork");
  Label(rows/2+2,"LEFT / RIGHT  Change eye","G  Cycle every 14s");
  Label(rows/2-1,"MOVE  Follow cursor","CLICK / B  Blink");
  Label(rows/2,"SPACE Pause / play","H  HUD");
  Label(rows/2+1,"Q     Exit","F1 Close help");
 }
 return frame.Append(E+"0m").ToString();
 }
 static void Main(){
  uint im,om;
  if(!GetConsoleMode(input,out im)||!GetConsoleMode(output,out om))return;
  try{
   if(!SetConsoleMode(output,om|5)||!SetConsoleMode(input,(im|0x90u)&~0x247u)){
    Console.WriteLine("Please open in Windows Terminal.");Thread.Sleep(3000);return;
   }
   Console.CancelKeyPress+=(s,e)=>{e.Cancel=true;quit=true;};
   Console.Write(E+"?1049h"+E+"?25l"+E+"?1003h"+E+"?1006h"+black+E+"2J");
   Init();
   Stopwatch clock=Stopwatch.StartNew();
   double last=0,sample=0;int count=0;
   while(!quit){
    double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.1,now-last);last=now;
    int w=Console.WindowWidth,h=Console.WindowHeight;
    if(w!=cols||h!=rows){dirty=true;cols=w;rows=h;}
    Poll();
    if(!paused)time+=dt;
    if(cols>=8&&rows>=4&&(!paused||dirty)){
     Console.Write(Draw(paused?0:dt));dirty=false;count++;
    }
    if(now-sample>1){fps=(int)Math.Round(count/(now-sample));sample=now;count=0;}
    Thread.Sleep(Math.Max(1,33-(int)((clock.Elapsed.TotalSeconds-now)*1000)));
   }
  }finally{
   Console.Write(E+"?1006l"+E+"?1003l"+E+"0m"+E+"?25h"+E+"?1049l");
   SetConsoleMode(input,im);SetConsoleMode(output,om);
  }
 }
}


