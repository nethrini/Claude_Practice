---
name: test-generator
description: Generates xUnit unit tests for a given .NET controller or API file. Use when the user asks to write tests or generate test cases.
---
## xUnit test generator
Read the target file
!cat $ARGUMENTS
Instructions
# Read the file above and write xUnit unit tests for every public method or endpoint in it.

Mock all constructor dependencies using Moq
One [Fact] per scenario; use [Theory] + [InlineData] for data-driven cases
Name tests as MethodName_Scenario_ExpectedResult
Include happy path, null/empty inputs, and error cases
Use Arrange / Act / Assert comments in each test
Output a single .cs file, ready to paste and run