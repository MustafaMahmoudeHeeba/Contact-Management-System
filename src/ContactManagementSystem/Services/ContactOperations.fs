// ContactOperations.fs
// This file contains the main business logic of the application: add, update, delete,
// find, search and list contacts.
// Contacts live in an immutable Map<int, Contact> (key = contact Id). Every operation
// takes the current Map and RETURNS A NEW Map; nothing is ever modified in place.
// Operations that can fail return Result<_, OperationError> instead of throwing.
// It must NOT know anything about Windows Forms, and it keeps no global state.
// Fit in the project: the UI calls these functions and keeps the latest Map;
// the tests call them directly without any GUI.
namespace ContactManagementSystem.Services
