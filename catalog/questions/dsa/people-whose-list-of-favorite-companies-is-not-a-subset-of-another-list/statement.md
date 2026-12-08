You are given `favorite_companies`, where `favorite_companies[i]` is the list of companies that person `i` likes. People are numbered from `0`.

A list is inside another list when every company in the first list also appears in the second list.

Return the indices of the people whose list is not inside any other person's list. Return them in increasing order.

## Constraints

- `1 <= favorite_companies.length <= 100`
- `1 <= favorite_companies[i].length <= 500`
- `1 <= favorite_companies[i][j].length <= 20`
- Every company name uses lowercase English letters only.
- The names inside one list are all different.
- No two lists hold the same set of companies.
