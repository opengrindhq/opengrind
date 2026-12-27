You get three lists of the same length, `names`, `departments` and `last_seen`. The user at index `i` is called `names[i]`, belongs to `departments[i]`, and was last active at time `last_seen[i]`. A higher time is more recent.

<figure data-figure="question"></figure>

For each department, find the user with the highest `last_seen`. If several users of a department tie for the highest, pick the one that comes first in the lists.

Return the names of these users, one for each department, in the order the departments first appear in `departments`.

## Constraints

- `1 <= names.length == departments.length == last_seen.length <= 10^5`
- Each name and each department is a string of 1 to 10 characters. No two users share a name.
- Two departments are the same only if their strings match exactly, spaces included.
- `0 <= last_seen[i] <= 10^9`
