using LibrarieModele;
using LibrarieModele.Enums;
using NivelStocareDate;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NivelUIWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private const int LUNGIME_MAXIMA_NUME = 15;

        private IStocareData adminStudenti;
        private readonly List<string> disciplineSelectate = new List<string>();
        private Student studentCurent;

        // new backing fields for bindings
        private string noteCurente = string.Empty;
        private bool isPIU;
        private bool isPCLP;
        private bool isPOO;
        private bool isDCE;
        private bool isFizica;

        private string selectedFormaFinantare = string.Empty;

        private bool isProgramCalculatoare;
        private bool isProgramAutomatica;
        private bool isProgramElectronica;
        private bool isProgramElectrotehnica;
        private bool isProgramEnergetica;
        private bool isProgramInginerieEconomica;

        public Student StudentCurent
        {
            get => studentCurent;
            set
            {
                studentCurent = value;
                OnPropertyChanged();
                // when current student changes update bound helper properties
                NoteCurente = studentCurent?.NoteAfisare ?? string.Empty;
                IsPIU = studentCurent?.Discipline?.Contains("PIU") ?? false;
                IsPCLP = studentCurent?.Discipline?.Contains("PCLP") ?? false;
                IsPOO = studentCurent?.Discipline?.Contains("POO") ?? false;
                IsDCE = studentCurent?.Discipline?.Contains("DCE") ?? false;
                IsFizica = studentCurent?.Discipline?.Contains("Fizica") ?? false;

                SelectedFormaFinantare = studentCurent?.FormaFinantare ?? string.Empty;

                // set program flags according to StudentCurent.ProgramSTD
                if (studentCurent != null)
                {
                    SetProgramFlags(studentCurent.ProgramSTD);
                }
                else
                {
                    SetProgramFlags(ProgramStudiu.Calculatoare);
                }
            }
        }

        // Property to bind notes for editing
        public string NoteCurente
        {
            get => noteCurente;
            set
            {
                if (noteCurente == value) return;
                noteCurente = value;
                OnPropertyChanged();
                // apply to model when editing an existing student
                if (StudentCurent != null)
                {
                    StudentCurent.ExtrageNote(noteCurente);
                    // notify DataGrid to refresh display (if needed)
                    dgStudenti.Items.Refresh();
                    dgStudentiGasiti.Items.Refresh();
                }
            }
        }

        // Bindable flags for each discipline
        public bool IsPIU
        {
            get => isPIU;
            set
            {
                if (isPIU == value) return;
                isPIU = value;
                OnPropertyChanged();
                UpdateDiscipline("PIU", value);
            }
        }

        public bool IsPCLP
        {
            get => isPCLP;
            set
            {
                if (isPCLP == value) return;
                isPCLP = value;
                OnPropertyChanged();
                UpdateDiscipline("PCLP", value);
            }
        }

        public bool IsPOO
        {
            get => isPOO;
            set
            {
                if (isPOO == value) return;
                isPOO = value;
                OnPropertyChanged();
                UpdateDiscipline("POO", value);
            }
        }

        public bool IsDCE
        {
            get => isDCE;
            set
            {
                if (isDCE == value) return;
                isDCE = value;
                OnPropertyChanged();
                UpdateDiscipline("DCE", value);
            }
        }

        public bool IsFizica
        {
            get => isFizica;
            set
            {
                if (isFizica == value) return;
                isFizica = value;
                OnPropertyChanged();
                UpdateDiscipline("Fizica", value);
            }
        }

        // Forma finantare binding
        public string SelectedFormaFinantare
        {
            get => selectedFormaFinantare;
            set
            {
                if (selectedFormaFinantare == value) return;
                selectedFormaFinantare = value;
                OnPropertyChanged();
                if (StudentCurent != null)
                {
                    StudentCurent.FormaFinantare = selectedFormaFinantare ?? string.Empty;
                    dgStudenti.Items.Refresh();
                    dgStudentiGasiti.Items.Refresh();
                }
            }
        }

        // ProgramStudiu flags binding
        public bool IsProgramCalculatoare
        {
            get => isProgramCalculatoare;
            set
            {
                if (isProgramCalculatoare == value) return;
                isProgramCalculatoare = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.Calculatoare);
            }
        }

        public bool IsProgramAutomatica
        {
            get => isProgramAutomatica;
            set
            {
                if (isProgramAutomatica == value) return;
                isProgramAutomatica = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.Automatica);
            }
        }

        public bool IsProgramElectronica
        {
            get => isProgramElectronica;
            set
            {
                if (isProgramElectronica == value) return;
                isProgramElectronica = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.Electronica);
            }
        }

        public bool IsProgramElectrotehnica
        {
            get => isProgramElectrotehnica;
            set
            {
                if (isProgramElectrotehnica == value) return;
                isProgramElectrotehnica = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.Electrotehnica);
            }
        }

        public bool IsProgramEnergetica
        {
            get => isProgramEnergetica;
            set
            {
                if (isProgramEnergetica == value) return;
                isProgramEnergetica = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.Energetica);
            }
        }

        public bool IsProgramInginerieEconomica
        {
            get => isProgramInginerieEconomica;
            set
            {
                if (isProgramInginerieEconomica == value) return;
                isProgramInginerieEconomica = value;
                OnPropertyChanged();
                if (value) ApplyProgram(ProgramStudiu.InginerieEconomica);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            adminStudenti = StocareFactory.GetAdministratorStocare();
            lbFormaFinantare.ItemsSource = FormaFinantareEnum.Toate;
            AfiseazaStudenti();
        }

        private void AfiseazaStudenti()
        {
            List<Student> studenti = adminStudenti.GetStudenti();
            lblNrStudenti.Content = $"Numar studenti: {studenti.Count}";
            dgStudenti.ItemsSource = studenti;
        }

        private void btnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string prenume = txtPrenume.Text.Trim();
            string sirNote = txtNote.Text.Trim();

            if (!ValideazaDateStudent(nume, prenume, sirNote))
            {
                return;
            }

            Student student = new Student();
            student.Nume = nume;
            student.Prenume = prenume;
            student.ExtrageNote(sirNote);
            student.ProgramSTD = GetProgramSelectatFromFlags();
            // use disciplineSelectate when creating a new student (checkbox bindings update this list)
            student.Discipline = new List<string>(disciplineSelectate);
            // use SelectedFormaFinantare if bound, otherwise fallback to ListBox direct selection
            student.FormaFinantare = string.IsNullOrEmpty(SelectedFormaFinantare) ? lbFormaFinantare.SelectedItem as string ?? string.Empty : SelectedFormaFinantare;

            adminStudenti.AddStudent(student);

            AfiseazaStudenti();
        }

        private void btnActualizeaza_Click(object sender, RoutedEventArgs e)
        {
            ReseteazaErori();

            if (string.IsNullOrEmpty(StudentCurent.Nume))
            {
                AfiseazaEroare(txtNume, tbErrNume, "Numele trebuie completat!");
                return;
            }

            // StudentCurent already updated via bindings (Prenume, NoteCurente, discipline flags, SelectedFormaFinantare, program flags)
            adminStudenti.UpdateStudent(StudentCurent);

            AfiseazaStudenti();
            dgStudenti.SelectedItem = null;
            btnActualizeaza.IsEnabled = false;
            tbWarningActualizare.Visibility = Visibility.Collapsed;
        }

        private void btnReseteaza_Click(object sender, RoutedEventArgs e)
        {
            // Deselect grid and clear current student (update bindings)
            dgStudenti.SelectedItem = null;
            StudentCurent = null;

            btnActualizeaza.IsEnabled = false;
            tbWarningActualizare.Visibility = Visibility.Collapsed;

            // Clear input fields (note: txtNote is bound to NoteCurente)
            txtNume.Clear();
            txtPrenume.Clear();
            // NoteCurente will be cleared below (updates txtNote via binding)

            // Reset program to default and notify bindings
            SetProgramFlags(ProgramStudiu.Calculatoare);

            // Clear discipline flags and the creation-time list
            IsPIU = false;
            IsPCLP = false;
            IsPOO = false;
            IsDCE = false;
            IsFizica = false;
            disciplineSelectate.Clear();

            // Clear selected forma finantare (ListBox + bound property)
            lbFormaFinantare.SelectedIndex = -1;
            SelectedFormaFinantare = string.Empty;

            // Clear notes helper (propagates to model when applicable)
            NoteCurente = string.Empty;

            ReseteazaErori();
        }

        private void btnCauta_Click(object sender, RoutedEventArgs e)
        {
            string numeCautat = txtCautareNume.Text.Trim();
            List<Student> studentiGasiti = adminStudenti.CautaStudentiDupaNume(numeCautat);
            lblNrStudentiGasiti.Content = $"Numar studenti gasiti: {studentiGasiti.Count}";
            dgStudentiGasiti.ItemsSource = studentiGasiti;
        }

        private void dgStudenti_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StudentCurent = dgStudenti.SelectedItem as Student;
            if (StudentCurent == null) return;

            btnActualizeaza.IsEnabled = true;
            tbWarningActualizare.Visibility = Visibility.Visible;
        }

        private void btnMeniuAdauga_Click(object sender, RoutedEventArgs e)
        {
            panelAdauga.Visibility = Visibility.Visible;
            panelCauta.Visibility = Visibility.Collapsed;
        }

        private void btnMeniuCauta_Click(object sender, RoutedEventArgs e)
        {
            panelAdauga.Visibility = Visibility.Collapsed;
            panelCauta.Visibility = Visibility.Visible;
        }

        private ProgramStudiu GetProgramSelectat()
        {
            if (rbAutomatica.IsChecked == true)
                return ProgramStudiu.Automatica;
            if (rbElectronica.IsChecked == true)
                return ProgramStudiu.Electronica;
            if (rbElectrotehnica.IsChecked == true)
                return ProgramStudiu.Electrotehnica;
            if (rbEnergetica.IsChecked == true)
                return ProgramStudiu.Energetica;
            if (rbInginerieEconomica.IsChecked == true)
                return ProgramStudiu.InginerieEconomica;

            // Optiunea implicita este Calculatoare
            return ProgramStudiu.Calculatoare;
        }

        // helper to get program from flags (used when creating new student)
        private ProgramStudiu GetProgramSelectatFromFlags()
        {
            if (IsProgramAutomatica) return ProgramStudiu.Automatica;
            if (IsProgramElectronica) return ProgramStudiu.Electronica;
            if (IsProgramElectrotehnica) return ProgramStudiu.Electrotehnica;
            if (IsProgramEnergetica) return ProgramStudiu.Energetica;
            if (IsProgramInginerieEconomica) return ProgramStudiu.InginerieEconomica;
            return ProgramStudiu.Calculatoare;
        }

        private void Disciplina_CheckedChanged(object sender, RoutedEventArgs e)
        {
            // legacy handler kept for compatibility when CheckBoxes were not bound.
            // New behavior is implemented via IsPIU/IsPCLP/... properties.
            CheckBox cb = sender as CheckBox;
            if (cb == null) return;

            string disciplina = cb.Content?.ToString() ?? string.Empty;

            if (cb.IsChecked == true)
            {
                if (!disciplineSelectate.Contains(disciplina))
                    disciplineSelectate.Add(disciplina);
            }
            else
            {
                disciplineSelectate.Remove(disciplina);
            }
        }

        // helper to synchronize discipline selections with model or new-student list
        private void UpdateDiscipline(string disciplina, bool isSelected)
        {
            if (StudentCurent != null)
            {
                if (isSelected)
                {
                    if (!StudentCurent.Discipline.Contains(disciplina))
                        StudentCurent.Discipline.Add(disciplina);
                }
                else
                {
                    StudentCurent.Discipline.Remove(disciplina);
                }

                // refresh datagrids to show updated DisciplineAfisare
                dgStudenti.Items.Refresh();
                dgStudentiGasiti.Items.Refresh();
            }
            else
            {
                if (isSelected)
                {
                    if (!disciplineSelectate.Contains(disciplina))
                        disciplineSelectate.Add(disciplina);
                }
                else
                {
                    disciplineSelectate.Remove(disciplina);
                }
            }
        }

        // apply selected program to model and update flags so only one radio is checked
        private void ApplyProgram(ProgramStudiu program)
        {
            if (StudentCurent != null)
            {
                StudentCurent.ProgramSTD = program;
                dgStudenti.Items.Refresh();
                dgStudentiGasiti.Items.Refresh();
            }

            // update flags to reflect selection (avoid recursion by setting backing fields directly)
            isProgramCalculatoare = program == ProgramStudiu.Calculatoare;
            isProgramAutomatica = program == ProgramStudiu.Automatica;
            isProgramElectronica = program == ProgramStudiu.Electronica;
            isProgramElectrotehnica = program == ProgramStudiu.Electrotehnica;
            isProgramEnergetica = program == ProgramStudiu.Energetica;
            isProgramInginerieEconomica = program == ProgramStudiu.InginerieEconomica;

            // raise property changed for all program flags
            OnPropertyChanged(nameof(IsProgramCalculatoare));
            OnPropertyChanged(nameof(IsProgramAutomatica));
            OnPropertyChanged(nameof(IsProgramElectronica));
            OnPropertyChanged(nameof(IsProgramElectrotehnica));
            OnPropertyChanged(nameof(IsProgramEnergetica));
            OnPropertyChanged(nameof(IsProgramInginerieEconomica));
        }

        private void SetProgramFlags(ProgramStudiu program)
        {
            // set backing fields and notify — used when StudentCurent changes
            isProgramCalculatoare = program == ProgramStudiu.Calculatoare;
            isProgramAutomatica = program == ProgramStudiu.Automatica;
            isProgramElectronica = program == ProgramStudiu.Electronica;
            isProgramElectrotehnica = program == ProgramStudiu.Electrotehnica;
            isProgramEnergetica = program == ProgramStudiu.Energetica;
            isProgramInginerieEconomica = program == ProgramStudiu.InginerieEconomica;

            OnPropertyChanged(nameof(IsProgramCalculatoare));
            OnPropertyChanged(nameof(IsProgramAutomatica));
            OnPropertyChanged(nameof(IsProgramElectronica));
            OnPropertyChanged(nameof(IsProgramElectrotehnica));
            OnPropertyChanged(nameof(IsProgramEnergetica));
            OnPropertyChanged(nameof(IsProgramInginerieEconomica));
        }

        private bool ValideazaDateStudent(string nume, string prenume, string sirNote)
        {
            ReseteazaErori();

            if (string.IsNullOrEmpty(nume))
            {
                AfiseazaEroare(txtNume, tbErrNume, "Numele trebuie completat!");
                return false;
            }

            if (nume.Length > LUNGIME_MAXIMA_NUME)
            {
                AfiseazaEroare(txtNume, tbErrNume, $"Numele nu poate depasi {LUNGIME_MAXIMA_NUME} caractere!");
                return false;
            }

            if (string.IsNullOrEmpty(prenume))
            {
                AfiseazaEroare(txtPrenume, tbErrPrenume, "Prenumele trebuie completat!");
                return false;
            }

            if (prenume.Length > LUNGIME_MAXIMA_NUME)
            {
                AfiseazaEroare(txtPrenume, tbErrPrenume, $"Prenumele nu poate depasi {LUNGIME_MAXIMA_NUME} caractere!");
                return false;
            }

            if (string.IsNullOrEmpty(sirNote))
            {
                AfiseazaEroare(txtNote, tbErrNote, "Sirul de note trebuie completat!");
                return false;
            }

            return true;
        }

        private void ReseteazaErori()
        {
            AscundeEroare(txtNume, tbErrNume);
            AscundeEroare(txtPrenume, tbErrPrenume);
            AscundeEroare(txtNote, tbErrNote);
        }

        private void AscundeEroare(TextBox textBox, TextBlock tbEroare)
        {
            textBox.ClearValue(Control.BorderBrushProperty);
            textBox.ClearValue(Control.BackgroundProperty);
            tbEroare.Text = string.Empty;
            tbEroare.Visibility = Visibility.Collapsed;
        }

        private void AfiseazaEroare(TextBox textBox, TextBlock tbEroare, string mesaj)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.Background = new SolidColorBrush(Color.FromRgb(255, 230, 230));
            tbEroare.Text = mesaj;
            tbEroare.Visibility = Visibility.Visible;
            textBox.Focus();
        }
    }
}
