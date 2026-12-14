using RoguLike.Entities;
using RoguLike.Entities.Bosses;
using RoguLike.Entities.Enemies;
using RoguLike.InventoryItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace RogulikeGame.Pages
{
    /// <summary>
    /// Логика взаимодействия для Game.xaml
    /// </summary>
    public partial class Game : Page
    {
        public Game()
        {
            InitializeComponent();
            this.DataContext = this;
            
        }

        public String floor { get; set; } = "1st floor";
        public int Health { get; set; } = 50;
        
     
        private void Fight(Player player, Enemy enemy)
        {
                

            bool dodged = false;
            bool frozen = false;
            double dd = 0.0;
            string user_choise = " ";
            double damage;
            Random random = new Random();

            Console.WriteLine($"Вы вступили в бой с {enemy.name}");

            while (player.HP > 0 && enemy.HP > 0)
            {
                if (!frozen)
                {
                    Console.WriteLine($"выберите действие: 1 - атака  2 - защита\nИгрок : {player.HP}\nВраг : {enemy.HP}");

                    user_choise = Console.ReadLine();
                    if (String.IsNullOrWhiteSpace(user_choise))
                    {
                        continue;
                    }
                    else
                    {
                        if (user_choise == "1")
                        {
                            damage = player.weapon.Attack - player.weapon.Attack * enemy.Deffence;
                            enemy.HP -= damage;
                            Console.WriteLine($"Вы нанесли {enemy.name} {damage} урона\nХП врага: {enemy.HP}");
                        }

                    }
                }
                else
                {
                    frozen = false;
                }

                if (user_choise == "2")
                {
                    if (random.Next(1, 10) <= 4)
                    {
                        dodged = true;
                    }
                    else
                    {
                        dodged = false;
                        dd = 0.7 + random.NextDouble();
                    }
                }

                if (enemy.HP > 0)
                {

                    Console.WriteLine($"Атакует {enemy.name}!");
                    if (dodged)
                    {
                        Console.WriteLine("Ты увернулся");
                        dodged = false;
                        continue;
                    }
                    else
                    {

                        if (enemy is VVG)
                        {
                            VVG en = (VVG)enemy;
                            if ((random.Next(1, 10) / 10) == en.krit_chance)
                            {
                                damage = enemy.Attack;
                                player.HP -= damage;
                                Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");
                            }
                            else
                            {
                                damage = enemy.Attack - player.armor.Deffense + dd;
                                player.HP -= damage;
                                Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");
                            }

                        }

                        else if (enemy is ArchimagCPP)
                        {
                            damage = enemy.Attack - player.armor.Deffense + dd;
                            player.HP -= damage;
                            Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");

                            ArchimagCPP mg = (ArchimagCPP)enemy;
                            if ((random.Next(1, 10)) / 10 == mg.freeze_chance)
                            {
                                Console.WriteLine("Игрок заморожен");
                                frozen = true;
                            }
                        }

                        else if (enemy is Pestov)
                        {
                            damage = enemy.Attack;
                            player.HP -= damage;
                            Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");

                            Pestov mg = (Pestov)enemy;
                            if ((random.Next(1, 10)) / 10 == mg.freeze_chance)
                            {
                                Console.WriteLine("Игрок заморожен");
                                frozen = true;
                            }


                        }

                        else if (enemy is Goblin)
                        {

                            Goblin en = (Goblin)enemy;
                            if ((random.Next(1, 10) / 10) == en.krit_chance)
                            {
                                damage = enemy.Attack;
                                player.HP -= damage;
                                Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");
                            }
                            else
                            {
                                damage = enemy.Attack - player.armor.Deffense + dd;
                                player.HP -= damage;
                                Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");
                            }

                        }

                        else if (enemy is Magician)
                        {
                            damage = enemy.Attack - player.armor.Deffense + dd;
                            player.HP -= damage;
                            Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");

                            Magician mg = (Magician)enemy;
                            if ((random.Next(1, 10)) / 10 == mg.freeze_chance)
                            {
                                Console.WriteLine("Игрок заморожен");
                                frozen = true;
                            }


                        }

                        else if (enemy is Skeleton)
                        {

                            damage = enemy.Attack;
                            player.HP -= damage;
                            Console.WriteLine($"Получен урон {damage} осталось {player.HP} ХП");
                        }

                    }
                }

                if (enemy.HP <= 0)
                {
                    Console.WriteLine($"{enemy.name} Повержен!");


                }
            }

        }


        

        public void Chest(Player player)
        {
            Random r = new Random();

            switch (r.Next(1, 4))
            {
                case 1:
                    player.HP = 100;
                    Console.WriteLine("Вам выпало зелье! Ваше здоровье полностью восстановлено");
                    SP.Children.Clear();
                    Border ImageContainer = new Border() { HorizontalAlignment = HorizontalAlignment.Center, Background = Brushes.AliceBlue, MinWidth = 100, MinHeight = 100, Margin = new Thickness(10) };
                    //image
                    SP.Children.Add(ImageContainer);
                    SP.Children.Add(new TextBlock(){ HorizontalAlignment = HorizontalAlignment.Center, Text = "Chest",FontSize = 25,Margin = new Thickness(10)});
                    Button btn = new Button() { MinHeight = 20, MaxWidth = 200, Content = "Open", FontWeight = FontWeights.ExtraBlack, Margin = new Thickness(10), BorderThickness = new Thickness(5), BorderBrush = Brushes.BlueViolet};
                    Trigger trigger = new Trigger();
//< Button MinHeight = "20" MaxWidth = "200" Content = "Open" FontWeight = "ExtraBlack"  BorderThickness = "5,5,5,5" BorderBrush = "BlueViolet" Click = "Button_Click" />



                    break;

                case 2:
                    int w = r.Next(0, Weapon.weapons.Count());
                    Console.WriteLine($"Вам выпало оружие {Weapon.weapons[w].Name} с уроном {Weapon.weapons[w].Attack}\n Ваше оружие : {player.weapon.Name} c Атакой {player.weapon.Attack}");
                    Console.WriteLine("Поменять настоящее оружие на данное?\n(1 - да  0 - нет)");
                    string user_input = Console.ReadLine();
                    while (String.IsNullOrWhiteSpace(user_input))
                    {
                        Console.WriteLine("Поменять настоящее оружие на данное?\n(1 - да  0 - нет)");
                        user_input = Console.ReadLine();
                    }
                    if (user_input == "1")
                    {
                        player.weapon = Weapon.weapons[w];
                        Console.WriteLine("Оружие заменено");
                    }


                    break;

                case 3:
                    int a = r.Next(0, Armor.armors.Count());
                    Console.WriteLine($"Вам выпали доспехи {Armor.armors[a].Name} c защитой {Armor.armors[a].Deffense}\n Ваши доспехи : {player.armor.Name} c защитой {player.armor.Deffense}");

                    Console.WriteLine("Поменять настоящие доспехи на данные?\n(1 - да  0 - нет)");
                    string user_inp = Console.ReadLine();
                    while (String.IsNullOrWhiteSpace(user_inp))
                    {
                        Console.WriteLine("Поменять настоящие доспехи на данные?\n(1 - да  0 - нет)");
                        user_inp = Console.ReadLine();
                    }

                    if (user_inp == "1")
                    {
                        player.armor = Armor.armors[a];
                        Console.WriteLine("Доспехи переодеты");
                    }


                    break;
            }
        }


        public void StartGame()
        {

            List<Enemy> enemies = new List<Enemy>();
            List<Enemy> bosses = new List<Enemy>();

            Player p = new Player(100, new Weapon("Sword", 12), new Armor("FFF", 0.5));
            Random r = new Random();

            int iter = 0;

            while (p.HP > 0)
            {
                enemies.Add(new Goblin());
                enemies.Add(new Skeleton());
                enemies.Add(new Magician());


                bosses.Add(new VVG());
                bosses.Add(new Kovalskiy());
                bosses.Add(new ArchimagCPP());
                bosses.Add(new Pestov());
                if (iter < 10)
                {

                    switch (r.Next(1, 3))
                    {
                        case 2:
                            Console.WriteLine("Вы нашли сундук");
                            Chest(p);
                            break;

                        case 1:
                            Console.WriteLine("Вы встретили врага");
                            Fight(p, enemies[r.Next(0, 3)]);

                            break;

                    }
                    iter += 1;


                }
                else
                {
                    Console.WriteLine("Вы добрались до босса");
                    Fight(p, bosses[r.Next(0, 4)]);
                    iter = 0;


                }
                Console.WriteLine("Нажмите,чтобы продолжить");
                Console.ReadKey();
                Console.Clear();



            }

            Console.WriteLine("Вы погибли! Игра окончена!");
        }

        
    } 


}

