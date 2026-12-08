You get two lists of the same length. Entry i of `managers` is the manager of leave request i, and entry i of `statuses` is that request's status: `pending`, `approved` or `rejected`.

Return one string for each manager who appears in at least one request. Each string is the manager's name, a colon, and the number of that manager's requests that are still pending. The strings must be in alphabetical order by name. A manager whose requests are all approved or rejected still gets a string, ending in `:0`.

## Constraints

- `1 <= managers.length == statuses.length <= 10^5`
- Each manager name is 1 to 10 lowercase English letters.
- Each status is exactly `pending`, `approved` or `rejected`.
