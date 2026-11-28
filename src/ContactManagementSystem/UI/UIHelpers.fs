// UIHelpers.fs
// This file contains small reusable Windows Forms helpers: message boxes, creating
// labels/text boxes/buttons at a position, reading text from a control, clearing and
// filling input fields, and converting a Contact into a ListView row.
// It must NOT contain business rules (validation, searching, add/delete logic);
// those belong to the Services layer.
// Fit in the project: ContactForm and MainForm use these helpers so that they stay
// short and focused on layout and user interaction.
namespace ContactManagementSystem.UI
