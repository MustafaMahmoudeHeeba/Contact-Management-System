// MainForm.fs
// This file builds the main application window: a searchable list of contacts with
// Add, Edit, Delete and Refresh buttons.
// Its responsibility is to wire user actions (clicks, typing in the search boxes) to
// ContactOperations and to redraw the list. Event handlers only call service functions;
// there is no business logic here.
// State: the form keeps ONE reference cell holding the current immutable Map of contacts.
// Each operation returns a new Map, which replaces the old one in that cell.
// Fit in the project: Program.fs creates this form and runs it; it uses ContactForm for
// the add/edit dialog and UIHelpers for repetitive control code.
namespace ContactManagementSystem.UI
