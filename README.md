# Activity 2

1. Missing input validation
- Copilot suggested adding data annotations in your User model and add model state checks in the controller POST and PUT endpoints

2. Handle failed lookups
-  We handle missing users specifically with 404, but wrapping the controller actions in a try-catch gives you a safety net for anything else that might go wrong (null references, serialization issues, etc.)
- To avoid repeating try-catch in every action, we should use global exception handling via middleware.

3. Optimize performance
- using a Dictionary<int, User>, which is excellent for fast lookups by ID
- prefer IEnumerable over List when returning data:
- adding paginatio