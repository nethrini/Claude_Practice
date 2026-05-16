---
name: ef-optimiser
description: Optimize Entity Framework Core queries and database usage in the given file.
---

Read the file at `$ARGUMENTS`.

Analyze the Entity Framework Core usage and identify:

1. Query performance issues
   - N+1 query problems
   - Unnecessary Includes
   - Over-fetching data
   - Missing projections
   - Premature materialization (`ToList`, `AsEnumerable`)

2. Tracking and memory issues
   - Missing `AsNoTracking`
   - Large object loading
   - Improper entity tracking
   - Inefficient collection loading

3. Database efficiency concerns
   - Missing pagination
   - Potential indexing concerns
   - Client-side evaluation
   - Multiple database round trips

4. Async and scalability issues
   - Missing async EF methods
   - Blocking calls
   - Potential thread blocking

5. Suggest optimized implementations
   - Rewrite inefficient queries
   - Suggest projection-based queries
   - Recommend batching/splitting where needed
   - Improve repository/query structure

For every issue:
- Explain why it is problematic
- Explain the performance impact
- Provide improved code examples
- Mention estimated scalability benefits where applicable

Focus on production-grade ASP.NET Core and EF Core best practices.