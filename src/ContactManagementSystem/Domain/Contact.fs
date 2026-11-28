// Contact.fs
// This file defines the core Contact record, the main piece of data in the application.
// A Contact is IMMUTABLE: to "change" one we create a copy with the `{ c with ... }` syntax.
// It also holds a few tiny pure helpers that only depend on a single Contact or string
// (trimming text, extracting digits from a phone number).
// It must NOT contain validation rules, collection logic (add/delete/search), or UI code.
// Fit in the project: Services build on this type, and the UI displays it.
namespace ContactManagementSystem.Domain
