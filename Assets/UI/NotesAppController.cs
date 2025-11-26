using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class Note
{
    public string Title;
    public string Text;
}

public class NotesAppController : MonoBehaviour
{
    private UIDocument _uiDoc;
    private VisualElement _root;

    private TextField _nameField;  
    private TextField _noteField;   
    private Button _addButton;     

    private ListView _notesListContainer; 
    
    private Label _detailTitleLabel;
    private Label _detailTextLabel;  

    // --- Lista de Datos (Memoria) ---
    private List<Note> _notes = new List<Note>();

    private void OnEnable()
    {
        _uiDoc = GetComponent<UIDocument>();
        _root = _uiDoc.rootVisualElement;

        // 1. BUSCAR ELEMENTOS (Los nombres deben coincidir EXACTAMENTE con tu UXML)
        _nameField = _root.Q<TextField>("name");
        _noteField = _root.Q<TextField>("note");
        _addButton = _root.Q<Button>("Afegir");

        _notesListContainer = _root.Q<ListView>("notesListContainer");

        _detailTitleLabel = _root.Q<Label>("detailTitleLabel");
        _detailTextLabel = _root.Q<Label>("detailTextLabel");

        // 2. CONFIGURAR EL BOTÓN
        if (_addButton != null)
        {
            _addButton.clicked += OnAddNoteClicked;
        }

        // 3. CONFIGURAR LA LISTA (ListView)
        if (_notesListContainer != null)
        {
            // A. Define cómo se crea visualmente cada fila
            _notesListContainer.makeItem = () =>
            {
                var label = new Label();
                label.AddToClassList("noteItem");
                return label;
            };

            // B. Define cómo se rellenan los datos en esa fila
            _notesListContainer.bindItem = (element, index) =>
            {
                // Asignamos el título de la nota al texto del Label
                (element as Label).text = _notes[index].Title;
            };

            // C. Conectar la lista visual con nuestra lista de datos
            _notesListContainer.itemsSource = _notes;
            _notesListContainer.fixedItemHeight = 30; // Altura fija en píxeles para evitar errores visuales

            // D. Qué pasa cuando seleccionas una nota
            _notesListContainer.selectionChanged += OnNoteSelected;
        }
    }

    private void OnAddNoteClicked()
    {
        // Validación: Si los campos están vacíos, no hacemos nada
        if (string.IsNullOrEmpty(_nameField.value) || string.IsNullOrEmpty(_noteField.value))
            return;

        // Crear nota nueva
        var note = new Note
        {
            Title = _nameField.value,
            Text = _noteField.value
        };

        // Añadir a la lista de datos
        _notes.Add(note);

        // AVISAR a la ListView de que hay datos nuevos para que se actualice
        _notesListContainer.RefreshItems(); 

        // Limpiar el formulario
        _nameField.value = "";
        _noteField.value = "";
    }

    private void OnNoteSelected(IEnumerable<object> selectedItems)
    {
        // Recuperar la nota seleccionada (con seguridad por si es null)
        var note = selectedItems.FirstOrDefault() as Note;
        
        if (note != null)
        {
            ShowNoteDetail(note);
        }
    }

    private void ShowNoteDetail(Note note)
    {
        // Mostrar los datos en el panel de la derecha
        _detailTitleLabel.text = note.Title;
        _detailTextLabel.text = note.Text;
    }
}