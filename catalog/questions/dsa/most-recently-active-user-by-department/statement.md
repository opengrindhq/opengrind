You get three lists of the same length. For each index `i`, `names[i]` is a user's name, `departments[i]` is the department that user belongs to, and `last_seen[i]` is the time that user was last active.

Return one name for each department that appears, in the order the departments first appear in `departments`. For each department, return the name of the user in it with the highest `last_seen`. If two users in the same department have the same highest value, return the one that comes first in the lists.

## Constraints

- `1 <= names.length == departments.length == last_seen.length <= 10^5`
- Each name and each department is a string of 1 to 10 characters.
- `0 <= last_seen[i] <= 10^9`
