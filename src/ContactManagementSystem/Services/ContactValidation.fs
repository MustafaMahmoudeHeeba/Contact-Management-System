// ContactValidation.fs
// This file contains the validation rules for contact data (name, phone, email).
// Each rule is a small pure function returning Result<_, ValidationError>, so normal
// validation failures are values, not exceptions.
// `validateContact` combines the rules and collects ALL errors at once, which lets the UI
// show every problem in one message.
// It must NOT store contacts, search them, or touch Windows Forms.
// Fit in the project: ContactOperations calls it before adding/updating, and the
// ContactForm calls it to give immediate feedback to the user.
namespace ContactManagementSystem.Services
