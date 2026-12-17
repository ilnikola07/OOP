using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using CodingSeb.Localization;

namespace Lab01OOP.TranslateExt
{
    // Словарь на C# для французского языка
    public class CustomFrenchLocalizer
    {
        private readonly Dictionary<string, string> _frDictionary = new Dictionary<string, string>
        {
            ["App.Title"] = "Travail de laboratoire 2",
            ["Tab.Main"] = "Général",
            ["Tab.Palette"] = "Palette de couleurs",
            ["Tab.Controls"] = "Contrôles",
            ["Tab.Containers"] = "Conteneurs",
            ["Tab.Data"] = "Données",
            ["Tab.Bindings"] = "Types de liaison",

            ["Settings.Personalization"] = "Paramètres de personnalisation",
            ["Settings.Theme"] = "Thème de l'application :",
            ["Settings.Language"] = "Langue de l'application :",
            ["Settings.Fonts"] = "Paramètres de police",
            ["Settings.Font"] = "Police :",
            ["Settings.FontSize"] = "Taille de police :",

            ["Theme.Light"] = "Clair",
            ["Theme.Dark"] = "Sombre",
            ["Theme.System"] = "Système",

            ["Palette.CurrentTheme"] = "Thème actuel : ",
            ["Palette.MainAndIndicator"] = "Couleurs principales et d'indication",
            ["Palette.Main"] = "Principal",
            ["Palette.Accent"] = "Accent",
            ["Palette.Success"] = "Succès",
            ["Palette.Error"] = "Erreur",
            ["Palette.Info"] = "Information",
            ["Palette.ShadesTitle"] = "Palette de nuances (10 nuances par couleur)",
            ["Palette.ColColor"] = "Couleur",
            ["Palette.ColRgb"] = "Code RVB",
            ["Palette.ColName"] = "Nom",
            ["Palette.GroupMain"] = "Principal (#F3F3F3)",
            ["Palette.GroupAccent"] = "Accent (#0078D7)",
            ["Palette.GroupSuccess"] = "Succès (#107C10)",
            ["Palette.GroupError"] = "Erreur (#D13438)",
            ["Palette.GroupInfo"] = "Information (#FF8C00)",

            ["Controls.ExpButtons"] = "Boutons (Accent / Critique + états)",
            ["Controls.ExpInputs"] = "Champs de saisie et listes",
            ["Controls.ExpText"] = "Texte et étiquettes",
            ["Controls.Accent"] = "Accent",
            ["Controls.Critical"] = "Critique",
            ["Controls.Switches"] = "Interrupteurs",
            ["Controls.Normal"] = "Normal",
            ["Controls.Pressed"] = "Appuyé",
            ["Controls.Loading"] = "Chargement",
            ["Controls.Disabled"] = "Désactivé",
            ["Controls.DisabledSwitch"] = "Désactivé",
            ["Controls.EnterText"] = "Entrez le texte...",
            ["Controls.Item1"] = "Élément 1",
            ["Controls.Item2"] = "Élément 2",
            ["Controls.Item3"] = "Élément 3",
            ["Controls.RichThis"] = "Ceci est un texte ",
            ["Controls.RichBold"] = "gras",
            ["Controls.RichAnd"] = " et ",
            ["Controls.RichItalic"] = "italique",
            ["Controls.RichTextEnd"] = ".",
            ["Controls.H1"] = "Titre 1 (H1)",
            ["Controls.H2"] = "Titre 2 (H2)",
            ["Controls.H3"] = "Titre 3 (H3)",
            ["Controls.Body"] = "Texte normal (Body)",
            ["Controls.Caption"] = "Légende (Caption)",
            ["Controls.TreeRoot1"] = "Nœud racine 1",
            ["Controls.TreeSub1_1"] = "Sous-nœud 1.1",
            ["Controls.TreeSub1_2"] = "Sous-nœud 1.2",
            ["Controls.TreeNested1_2_1"] = "Imbriqué 1.2.1",
            ["Controls.TreeRoot2"] = "Nœud racine 2",
            ["Controls.TreeSub2_1"] = "Sous-nœud 2.1",
            ["Controls.ExpDataGrid"] = "DataGrid (lié au ViewModel)",
            ["Controls.ColTitle"] = "Titre",
            ["Controls.ColActive"] = "Actif",
            ["Controls.ProgDeterminate"] = "Déterminé (65%)",
            ["Controls.ProgIndeterminate"] = "Indéterminé",
            ["Controls.ExpTooltips"] = "Info-bulles",
            ["Controls.HoverButton"] = "Survolez-moi",
            ["Controls.ButtonTooltip"] = "Ceci est une info-bulle !",
            ["Controls.HoverText"] = "Survolez aussi ce texte",
            ["Controls.TextTooltip"] = "ToolTip fonctionne aussi sur TextBlock",
            ["Controls.ExpMenus"] = "Menu et menu contextuel",
            ["Controls.MenuFile"] = "Fichier",
            ["Controls.MenuOpen"] = "Ouvrir",
            ["Controls.MenuSave"] = "Enregistrer",
            ["Controls.MenuExit"] = "Quitter",
            ["Controls.MenuEdit"] = "Édition",
            ["Controls.MenuCopy"] = "Copier",
            ["Controls.MenuPaste"] = "Coller",
            ["Controls.RightClickBtn"] = "Clic droit pour le menu contextuel",
            ["Controls.CtxAction1"] = "Action contextuelle 1",
            ["Controls.CtxAction2"] = "Action contextuelle 2",
            ["Controls.CtxAction3"] = "Action contextuelle 3",

            ["Sample.Item1"] = "Premier élément",
            ["Sample.Item2"] = "Deuxième élément",
            ["Sample.Item3"] = "Troisième élément",

            ["Containers.Grid"] = "Grid (Grille)",
            ["Containers.StackPanel"] = "StackPanel (Pile)",
            ["Containers.WrapPanel"] = "WrapPanel (Panneau enveloppant)",
            ["Containers.DockPanel"] = "DockPanel (Panneau d'ancrage)",
            ["Containers.Canvas"] = "Canvas (Toile)",

            ["Data.SourceTable"] = "Table source",
            ["Data.TargetTable"] = "Table cible",
            ["Data.ColColor"] = "Couleur",
            ["Data.ColName"] = "Nom",
            ["Data.Add"] = "Ajouter",
            ["Data.Delete"] = "Supprimer",
            ["Data.Copy"] = "Copier",
            ["Data.Paste"] = "Coller",
            ["Data.Clear"] = "Effacer",
            ["Color.White"] = "Blanc",
            ["Color.Blue"] = "Bleu",
            ["Color.Green"] = "Vert",
            ["Color.Red"] = "Rouge",
            ["Color.New"] = "Nouvelle couleur",
            ["Color.Copy"] = "(copie)",

            ["Bindings.Title"] = "Démonstration des modes de liaison",
            ["Bindings.Subtitle"] = "Modifiez le curseur sur l'onglet « Général » et observez les champs.",
            ["Bindings.OneTime"] = "OneTime (valeur fixée au chargement)",
            ["Bindings.OneWay"] = "OneWay (du ViewModel vers l'interface uniquement)",
            ["Bindings.TwoWayProp"] = "TwoWay + PropertyChanged (mise à jour instantanée)",
            ["Bindings.TwoWayLost"] = "TwoWay + LostFocus (mise à jour à la perte du focus)",
            ["Bindings.CurrentVal"] = "Valeur actuelle de FontSize dans ViewModel :"
        };

        public string GetTranslation(string key) =>
            _frDictionary.TryGetValue(key, out var val) ? val : $"[{key}]"; // Достаё  ключ из словаря
    }

    // Логика пр  выборе определённого языка 
    public class HybridLocalizationManager : INotifyPropertyChanged
    {
        public static HybridLocalizationManager Instance { get; } = new HybridLocalizationManager();

        private readonly CustomFrenchLocalizer _frenchLocalizer = new CustomFrenchLocalizer();
        private ResourceDictionary _englishDict;
        private string _currentLanguage = "ru"; 
        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage == value) 
                    return;
                _currentLanguage = value;

                if (value == "ru")
                {
                    UnloadEnglishDictionary();
                    Loc.Instance.CurrentLanguage = "ru"; // Если русский - загружаем сторонню библиотеку  
                }
                else if (value == "en")
                {
                    LoadEnglishDictionary(); // Если английский - загрузка в строеннного словаря WPF
                }
                else if (value == "fr")
                {
                    UnloadEnglishDictionary(); // Если французский - через собственный словарь-библиотеку
                }

                // Уведомляет XAML и модели об обновлении всех ключей
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
                LanguageChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string this[string key] => Translate(key);

        public string Translate(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            switch (_currentLanguage)
            {
                case "en":
                    // Bщет строку в подключённом ResourceDictionary
                    if (_englishDict != null && _englishDict.Contains(key))
                        return _englishDict[key]?.ToString();
                    return Application.Current.TryFindResource(key)?.ToString() ?? $"[{key}]";

                case "fr":
                    // Берёт из собственного словаря
                    return _frenchLocalizer.GetTranslation(key);

                default: // "ru"
                    // В остальных случаях берём из библиотеки CodingSeb.Localization
                    return Loc.Instance.Translate(key);
            }
        }

        /// <summary>
        /// Методы для работы английского языка.
        /// Использует встроенные ресурсы WPF. Переводы описаны как XAML-объекты.
        /// При переключении на английский язык словарь динамически добавляется в коллекцию Application.Current.Resources.MergedDictionaries, а поиск строк идёт через TryFindResource(key). 
        /// При уходе с английского словарь выгружается из памяти
        /// </summary>
        private void LoadEnglishDictionary()
        {
            if (_englishDict != null) 
                return;
            _englishDict = new ResourceDictionary
            {
                Source = new Uri("Resources/Strings.en.xaml", UriKind.Relative) // Создаёт объект словаря в памяти
            };
            Application.Current.Resources.MergedDictionaries.Add(_englishDict); // Подключение
        }

        private void UnloadEnglishDictionary()
        {
            if (_englishDict == null)
                return;
            Application.Current.Resources.MergedDictionaries.Remove(_englishDict);
            _englishDict = null; // Обнуляется
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler LanguageChanged;
    }
        
    [MarkupExtensionReturnType(typeof(BindingExpression))]
    public class LocTrExtension : MarkupExtension // Расширение разметки для XAML (замена {Tr 'Key'} на {ext:LocTr 'Key'})
    {
        public string Key { get; set; }
        public LocTrExtension(string key) => Key = key;
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var binding = new Binding($"[{Key}]")
            {
                Source = HybridLocalizationManager.Instance, // Создаёт привязку к текущему индексатору
                Mode = BindingMode.OneWay
            };
            return binding.ProvideValue(serviceProvider);
        }
    }
}