You get two lists of the same length. Entry `i` of `managers` is the name of the manager who handles leave request `i`. Entry `i` of `statuses` is that request's status: `pending`, `approved` or `rejected`.

Return one string for each manager who appears in `managers`. Each string is the manager's name, a colon, and how many of that manager's requests are `pending`, such as `ana:2`. A manager with no pending requests still gets a string, ending in `:0`.

List the strings in alphabetical order of the names.

<figure data-figure="question"></figure>

## Constraints

- `1 <= managers.length == statuses.length <= 10^5`
- Each manager name is 1 to 10 lowercase English letters.
- Each status is exactly `pending`, `approved` or `rejected`.
