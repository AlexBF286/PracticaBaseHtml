using System.Windows.Forms;
using PracticaBase;
using System.Speech.Recognition;
using System.Security.Cryptography.X509Certificates;

namespace PracticaEvaluable2
{
    public partial class MainForm : Form
    {
        SpeechRecognitionEngine listen = new SpeechRecognitionEngine(); //Motor de reconocimiento de voz.
        private UsersRepository Repository;

        public MainForm()
        {
            InitializeComponent();
            Repository = UsersRepository.GetInstance();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitUsersRepository();
            BuildMenu();
            InitListBoxes();
        }

        private void InitUsersRepository()
        {
            for (int i = 0; i < 100; i++)
            {
                var name = RandomUserDataGenerator.GetRandomName();
                AddStudent(Repository.GetNextUserId(), name, RandomUserDataGenerator.NameToMail(name), RandomUserDataGenerator.NameToCourse(name));
            }

            for (int i = 0; i < 5; i++)
            {
                var name = RandomUserDataGenerator.GetRandomName();
                AddAdmin(Repository.GetNextUserId(), name, RandomUserDataGenerator.NameToMail(name), "DAM"); ;
            }
        }

        private void AddStudent(int id, string name, string mail, string course)
        {
            var s = new Student(id, name, mail, course);
            Repository.Add(s);
        }

        private void AddAdmin(int id, string name, string mail, string department)
        {
            var a = new Admin(id, name, mail, department);
            Repository.Add(a);
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip();
            var file = new ToolStripMenuItem("File");
            menu.Items.Add(file);

            var help = new ToolStripMenuItem("Help"); //Creo el item.
            menu.Items.Add(help); // Añadi ese ítem a la barra de menú para que se muestre en la interfaz.
            help.DropDownItems.Add(new ToolStripSeparator()); //Decidi crear un separador dentro del menú Help como una de las
            //primeras prácticas. Use el DropDownItems porque cuando teniamos un ToolStripMenuItem, este podia contener submenús
            //(otros ítems dentro de ese menú), y para agregar estos submenús a un menú, usabamos esa propiedad.


            var manual = new ToolStripMenuItem("Manual");
            manual.ShortcutKeys = Keys.Control | Keys.H;
            manual.Click += (s, e) => ShowHelpForm();  // Acá llamariamos a ShowHelpForm al hacer clic.
            help.DropDownItems.Add(manual);


            var open = new ToolStripMenuItem("Open");
            open.ShortcutKeys = Keys.Control | Keys.O;
            open.Click += (s, e) => ShowDataGridForm();


            file.DropDownItems.Add(open);
            file.DropDownItems.Add(new ToolStripSeparator());

            var exit = new ToolStripMenuItem("Exit");
            exit.ShortcutKeys = Keys.Alt | Keys.F4;
            exit.Click += (s, e) => Application.Exit();
            file.DropDownItems.Add(exit);
            this.Controls.Add(menu);
        }

        private void InitListBoxes()
        {
            listBoxAdmins.Items.Clear();
            listBoxStudents.Items.Clear();
            Repository.GetStudents().ForEach(s => listBoxStudents.Items.Add(s.ToString()));
            Repository.GetAdmins().ForEach(s => listBoxAdmins.Items.Add(s.ToString()));
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.O)
            {
                ShowDataGridForm();
            }

            if (e.Alt && e.KeyCode == Keys.F4)
            {
                Application.Exit();
            }
        }

        private void ShowDataGridForm()
        {
            var usersForm = new UsersDataGridForm(this);
            usersForm.ShowDialog();
        }

        public void RefreshFormData()
        {
            InitListBoxes();
        }


        private void ShowHelpForm()
        {
            var helpForm = new HelpForm(); // Yo he creado un nuevo formulario, he declarado que dento del evento click al seleccionar manual, me abra un
            // nuevo formulario. 
            helpForm.ShowDialog();  //Y esto que me muestre ese formulaio.
        }

        private void btnVoicecommand_Click(object sender, EventArgs e)
        {

            try
            {

                listen.SetInputToDefaultAudioDevice(); //Esto es para que detecte lo que vamos diciendo.
                listen.LoadGrammar(new DictationGrammar()); //Diccionario. 
                listen.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(recognizer);
                //Lo que escucha nuestro programa lo va a enviar a nuestro método reconocedor de voz.
                listen.RecognizeAsync(RecognizeMode.Multiple); //Eso es para que reconozca nuestras palabras.


            }
            catch (InvalidOperationException)

            {
                MessageBox.Show("Microphone access has already been granted");
            }

        }
        private void recognizer(object sender, SpeechRecognizedEventArgs e)


        {
            foreach (RecognizedWordUnit word in e.Result.Words)
            {
                textvoz.Text += word.Text + " "; //Referencia a nuestro textbox, lo que se guarde en word
                //lo va a ir almacenando en el textbox. += es para que grabe todo lo que digamos. El espacio
               //entre comillas sirve como separador.
            }

        }

      
    }
}

