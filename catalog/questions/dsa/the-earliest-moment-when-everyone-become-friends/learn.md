## Pattern

Merge groups as friendships arrive in time order, and stop at the moment only one group is left.

## Key insight

A friendship between two people who are already in one group changes nothing. A friendship between two groups joins them. Once there is one group, everyone is acquainted, and the timestamp of the friendship that made it so is the answer.

## Questions that lead there

1. Write the simplest idea: after each log, check whether everyone is connected. What does that cost with 4,950 logs?
2. Which logs actually change who is connected to whom?
3. How many groups exist before any friendship, and how does each useful friendship change that number?
4. In what order must the logs be read, and what does the statement say about that?
5. What happens if one person never appears in any log?

## Traps

- **Counting friendships.** Ask: "Does a friendship between two people who already know each other help?" Let them run `redundant-friendship`.
- **Reading the logs as given.** Ask: "Are the logs in the order they happened?" Let them run `logs-out-of-order`.
- **Forgetting the lonely person.** Ask: "What does the answer look like if one person never gets a friend?" Let them run `never-joined`.

## Prerequisites

- Sorting a list of records by one field.
- Keeping track of groups as people link up.
