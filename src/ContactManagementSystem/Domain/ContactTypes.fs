namespace ContactManagementSystem.Domain

/// Validation errors that can occur when validating a contact.
type ValidationError =
    | EmptyName
    | NameTooShort
    | EmptyPhone
    | InvalidPhone
    | InvalidEmail

/// Errors that can occur during contact operations.
type OperationError =
    | InvalidContact of ValidationError list
    | DuplicateId of int
    | DuplicatePhone of string
    | ContactNotFound of int