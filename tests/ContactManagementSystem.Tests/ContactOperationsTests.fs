// ContactOperationsTests.fs
// This file tests the Services layer logic in ContactOperations: adding, updating,
// deleting, finding, listing and searching contacts (by name and by phone), including
// failure cases such as duplicate Ids, unknown Ids and invalid data.
// Every test starts from a small immutable Map, so tests are independent of each other
// and need no Windows Forms.
// Fit in the project: Member 4 runs these tests to check Member 2's work.
namespace ContactManagementSystem.Tests
