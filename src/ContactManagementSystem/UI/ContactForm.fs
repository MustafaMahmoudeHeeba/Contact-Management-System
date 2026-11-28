// ContactForm.fs
// This file builds the modal dialog used to ADD a new contact or EDIT an existing one
// (Name, Phone, Email fields plus Save and Cancel buttons).
// Its job is only user interaction: read the fields, ask ContactValidation whether the data
// is acceptable, show errors, and hand the validated Contact back to the caller.
// It does NOT add, update or store contacts; MainForm does that through ContactOperations.
// Fit in the project: MainForm calls `ContactForm.show` and receives Some contact
// (user pressed Save) or None (user cancelled).

namespace ContactManagementSystem.UI
