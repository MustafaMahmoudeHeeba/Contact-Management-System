// ContactTypes.fs
// This file defines the small discriminated unions (DUs) that describe what can go
// wrong in the application: validation errors and operation errors.
// Its responsibility is only to NAME the possible outcomes, so the rest of the code can
// use pattern matching instead of exceptions or magic strings.
// It contains no logic, no message text, and no Windows Forms code.
// Fit in the project: it is the first file compiled. Services return these types
// and the UI turns them into friendly messages for the user.
namespace ContactManagementSystem.Domain
