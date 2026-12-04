using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Collections.Generic;

public class Run {
 public int Day=1, Hour=8, Cash=55, Energy=80, Food=75, Health=100, Rep=0, Xp=0, Trade=0, Grit=0, Wit=0;
 public int Enemy, MaxEnemy, Guard, Intent, Event, Shows;
 public bool Home;
 public string Note="У вокзала открылась столовая. До вечера можно взять смену на разгрузке.";
}
public class District : Form {
 Run s=new Run(); Random r=new Random(); string tab="Район";
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NochnoiRaion");
 static string save=Path.Combine(dir,"career.xml");
 List<KeyValuePair<RectangleF,Action>> hits=new List<KeyValuePair<RectangleF,Action>>();
 Color coal=Color.FromArgb(21,26,34), paper=Color.FromArgb(236,225,199), gold=Color.FromArgb(255,178,78), muted=Color.FromArgb(174,184,184);
 Graphics g; int index;
 public District(bool test=false){
 Text="Ночной район"; ClientSize=new Size(1020,690); MinimumSize=new Size(800,600); DoubleBuffered=true; BackColor=coal; Font=new Font("Segoe UI",10);
 if(!test && File.Exists(save)){try{using(var f=File.OpenRead(save))s=(Run)new XmlSerializer(typeof(Run)).Deserialize(f);}catch{MessageBox.Show("Сохранение не читается. Исходный файл будет доступен в резервной копии после следующего хода.");}}
 }
 void Save(){try{Directory.CreateDirectory(dir); string tmp=save+".tmp"; using(var f=File.Create(tmp))new XmlSerializer(typeof(Run)).Serialize(f,s);if(File.Exists(save))File.Replace(tmp,save,save+".bak");else File.Move(tmp,save);}catch(IOException){s.Note+=" • Не удалось записать сохранение.";}}
 void Box(float x,float y,float w,float h,Color c){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
 void Label(string t,float x,float y,float size,Color c,bool bold=false){using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var b=new SolidBrush(c))g.DrawString(t,f,b,x,y);}
 void Hit(RectangleF rect,Action a){hits.Add(new KeyValuePair<RectangleF,Action>(rect,a));}
 void Card(string title,string sub,Action a){int i=index++;int x=30+(i%2)*480,y=390+(i/2)*67; Box(x,y,465,59,Color.FromArgb(43,51,60));Box(x,y,3,59,gold);Label(title,x+13,y+4,18,paper,true);Label(sub,x+13,y+30,14,muted);Hit(new RectangleF(x,y,465,59),a);}
 void City(){using(var b=new LinearGradientBrush(new Rectangle(0,0,1000,177),Color.FromArgb(36,38,66),Color.FromArgb(182,109,91),90))g.FillRectangle(b,0,0,1000,177);using(var b=new SolidBrush(paper))g.FillEllipse(b,795,16,63,63);
 var n=new Random(23);for(int layer=0;layer<2;layer++)for(int x=0;x<1000;){int w=n.Next(25,72),h=n.Next(19,layer==0?100:64);Box(x,177-h,w,h,layer==0?Color.FromArgb(68,65,84):coal);for(int xx=x+5;xx<x+w-5;xx+=10)for(int y=183-h;y<171;y+=13)if(n.Next(4)==0)Box(xx,y,4,5,gold);x+=w+3;}
 }
 protected override void OnPaint(PaintEventArgs e){g=e.Graphics;g.ScaleTransform(ClientSize.Width/1000f,ClientSize.Height/680f);hits.Clear();index=0;City();Label("НОЧНОЙ РАЙОН",28,16,43,paper,true);Label("ДЕНЬ "+s.Day+"   /   "+s.Hour.ToString("00")+":00",32,77,18,paper,true);
 Label(s.Cash+" ₽",30,184,27,gold,true);Label("Силы "+s.Energy+"     Сытость "+s.Food+"     Здоровье "+s.Health+"     Репутация "+s.Rep+"     Опыт "+s.Xp,175,192,18,paper);
 string[] tabs={"Район","Навыки","Казино","Лига"};for(int j=0;j<4;j++){string t=tabs[j];int x=30+j*239;Box(x,235,229,37,tab==t?gold:Color.FromArgb(47,54,63));Label(t,x+14,241,17,tab==t?coal:paper,true);Hit(new RectangleF(x,235,229,37),delegate{tab=t;});}
 string title=s.Enemy>0?"Раунд • соперник "+s.Enemy+"/"+s.MaxEnemy+" • запас сил "+s.Guard+"/6":s.Event>0?"Встреча в районе":tab=="Район"?(s.Home?"Твоя комната":"Привокзальная площадь"):tab=="Казино"?"Кости в задней комнате":tab=="Лига"?"Подпольная лига":"Школа улицы";
 Label(title,28,291,29,paper,true);string hint=s.Enemy>0?"Намерение соперника — "+new[]{"натиск","передышка","защита"}[s.Intent]:s.Event>0?new[]{"","У киоска ищут помощника на срочный заказ.","Похолодало. В ночлежке осталось одно место.","Сосед просит денег на ужин."}[s.Event]:tab=="Район"?"Цель сезона — накопить 1 200 ₽ и снять комнату.":tab=="Казино"?"Два кубика. Выбери диапазон суммы. Ставка 10 ₽. Выплата включает ставку.":tab=="Лига"?"Побеждай за призовые или собери зрителей на свой вечер.":"Каждый уровень стоит 3 опыта. Предел каждого навыка — 5.";
 Label(hint,30,344,16,muted);
 if(s.Enemy>0){Card("Темп","1 сила • стабильные очки раунда",()=>Fight(0));Card("Риск","3 силы • больше очков против передышки",()=>Fight(1));Card("Выждать","+2 силы • снижает потери при натиске",()=>Fight(2));Card("Снять заявку","Завершить матч без призовых",()=>{s.Enemy=0;s.Note="Ты снялся с матча.";});}
 else if(s.Event>0){Card("Откликнуться",new[]{"","−8 сил • +35 ₽","−12 ₽ • +15 здоровья","−10 ₽ • +2 репутации"}[s.Event],()=>Choice());Card("Пройти мимо","Вернуться к своим делам",()=>{s.Event=0;s.Note="Ты продолжил путь.";});}
 else if(tab=="Район"){Card("Разгрузить товар","3 часа • −18 сил • от 40 ₽",()=>Work(true));Card("Сдать вторсырьё","2 часа • −8 сил • от 17 ₽",()=>Work(false));Card("Поесть в столовой","15 ₽ • +45 сытости • 1 час",()=>{if(Pay(15)){s.Food=Math.Min(100,s.Food+45);s.Note="Горячий обед.";Time(1);}});Card("Переночевать",s.Home?"Дома • полное восстановление сил":"До следующего утра • +55 сил",()=>Sleep());Card("Снять комнату",s.Home?"Комната уже твоя":"1 200 ₽ • улучшенный отдых навсегда",()=>{if(!s.Home&&Pay(1200)){s.Home=true;s.Note="Ключ у тебя. Сезон пройден! Можно продолжать карьеру в лиге.";}});}
 else if(tab=="Навыки"){Card("Торг  "+s.Trade+"/5","+7 ₽ к каждой подработке",()=>Skill(0));Card("Стойкость  "+s.Grit+"/5","Меньше потерь здоровья в матчах",()=>Skill(1));Card("Чутьё  "+s.Wit+"/5","+1 зритель на каждом своём турнире",()=>Skill(2));}
 else if(tab=="Казино"){Card("Низкие • 2–6","15 исходов из 36 • выплата 22 ₽",()=>Dice(0));Card("Семёрка","6 исходов из 36 • выплата 55 ₽",()=>Dice(1));Card("Высокие • 8–12","15 исходов из 36 • выплата 22 ₽",()=>Dice(2));}
 else {Card("Выйти на арену","Взнос 10 ₽ • от 40 здоровья и 20 сил",()=>StartFight());Card("Камерный турнир","Расходы 35 ₽ • билет 7 ₽ • от 2 репутации",()=>Show(false));Card("Большая афиша","Расходы 90 ₽ • билет 10 ₽ • от 6 репутации",()=>Show(true));}
 Box(0,606,1000,74,Color.FromArgb(30,36,44));Label("ХРОНИКА",30,613,13,gold,true);Label(s.Note,30,637,16,paper);}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);var p=new PointF(e.X*1000f/ClientSize.Width,e.Y*680f/ClientSize.Height);foreach(var h in hits)if(h.Key.Contains(p)){h.Value();Save();Invalidate();break;}}
 bool Pay(int n){if(s.Cash<n){s.Note="Не хватает денег. Вторсырьё можно сдавать без взноса.";return false;}s.Cash-=n;return true;}
 void Time(int h){s.Hour+=h;s.Food=Math.Max(0,s.Food-4*h);if(s.Food==0)s.Health=Math.Max(1,s.Health-4);if(s.Hour>=24){s.Hour-=24;s.Day++;}if(s.Enemy==0&&s.Event==0&&r.Next(100)<18)s.Event=r.Next(1,4);}
 void Work(bool heavy){int cost=heavy?18:8;if(s.Energy<cost){s.Note="Сил на смену не хватает. Пора переночевать.";return;}s.Energy-=cost;int cash=(heavy?40:17)+7*s.Trade+r.Next(9);s.Cash+=cash;s.Xp+=heavy?2:1;s.Note="Смена окончена. Заработано "+cash+" ₽.";Time(heavy?3:2);}
 void Sleep(){s.Day++;s.Hour=8;s.Energy=Math.Min(100,s.Energy+(s.Home?100:55));s.Health=Math.Min(100,s.Health+(s.Home?32:16));s.Food=Math.Max(0,s.Food-12);s.Note="Наступило утро. Силы восстановлены.";}
 void Skill(int i){int v=i==0?s.Trade:i==1?s.Grit:s.Wit;if(v>=5||s.Xp<3){s.Note=v>=5?"Навык освоен полностью.":"Нужно 3 опыта. Работай или участвуй в матчах.";return;}s.Xp-=3;if(i==0)s.Trade++;else if(i==1)s.Grit++;else s.Wit++;s.Note="Навык улучшен.";}
 void Dice(int pick){if(!Pay(10))return;int a=r.Next(1,7),b=r.Next(1,7),sum=a+b;int won=(sum<7?0:sum==7?1:2)==pick?(pick==1?55:22):0;s.Cash+=won;s.Note="Кубики: "+a+" и "+b+". "+(won>0?"Выплата "+won+" ₽.":"Ставка проиграна.");Time(1);}
 void Choice(){if(s.Event==1){if(s.Energy<8){s.Note="Нужно 8 сил.";return;}s.Energy-=8;s.Cash+=35;}else if(s.Event==2){if(!Pay(12))return;s.Health=Math.Min(100,s.Health+15);}else{if(!Pay(10))return;s.Rep+=2;}s.Event=0;s.Xp++;s.Note="Встреча завершена. +1 опыт.";}
 void StartFight(){if(s.Health<40||s.Energy<20){s.Note="Для выхода нужны 40 здоровья и 20 сил.";return;}if(!Pay(10))return;s.Energy-=20;s.MaxEnemy=s.Enemy=15+Math.Min(15,s.Rep);s.Guard=6;s.Intent=r.Next(3);s.Note="Матч начался. Следи за намерением соперника.";}
 void Fight(int move){int cost=move==0?1:move==1?3:0;if(s.Guard<cost){s.Note="Недостаточно сил раунда. Выбери «Выждать».";return;}int score=move==0?5:move==1?(s.Intent==1?13:8):1;if(s.Intent==2)score=Math.Max(1,score-4);s.Guard=Math.Min(6,s.Guard-cost+(move==2?2:0));s.Enemy=Math.Max(0,s.Enemy-score);int loss=s.Enemy==0?0:Math.Max(0,(s.Intent==0?10:s.Intent==1?2:4)-s.Grit-(move==2?7:0));s.Health=Math.Max(1,s.Health-loss);s.Note="Раунд: "+score+" очк. • потеря здоровья "+loss+".";if(s.Enemy==0){s.Rep+=2;s.Xp+=3;s.Cash+=50;s.Note="Победа! +50 ₽, +2 репутации, +3 опыта.";Time(2);}else if(s.Health<15){s.Enemy=0;s.Note="Судья остановил матч. Восстановись перед следующим выходом.";Time(2);}else s.Intent=r.Next(3);}
 void Show(bool big){if(s.Rep<(big?6:2)){s.Note="Пока мало репутации. Выигрывай матчи.";return;}int cost=big?90:35;if(!Pay(cost))return;int fans=r.Next(2,big?17:9)+s.Wit+Math.Min(s.Rep/4,7);int net=fans*(big?10:7)-cost;s.Cash+=cost+net;s.Shows++;s.Xp+=2;s.Rep+=net>=0?1:0;s.Note="Зрителей: "+fans+". Итог вечера: "+net+" ₽. +2 опыта.";Time(3);}
 public static int Main(string[] args){Application.EnableVisualStyles();if(args.Length>0&&args[0]=="--test"){using(var f=new District(true)){f.Work(true);if(f.s.Cash<95)return 1;f.s.Event=0;f.StartFight();for(int i=0;i<80&&f.s.Enemy>0;i++)f.Fight(f.s.Guard>0?0:2);if(f.s.Enemy!=0)return 2;using(var bmp=new Bitmap(1020,690))f.DrawToBitmap(bmp,new Rectangle(0,0,1020,690));}return 0;}Application.Run(new District());return 0;}
}