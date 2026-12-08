A garage has `cars` cars waiting for repair, and a crew of mechanics. Mechanic `i` has a skill rank `ranks[i]`. A mechanic with rank `r` who repairs `n` cars needs `r × n × n` minutes to do all of them. The mechanics work at the same time, and each car goes to exactly one mechanic. A mechanic may repair no cars at all.

Return the least number of minutes needed until every car is repaired.

## Constraints

- `1 <= ranks.length <= 10^5`
- `1 <= ranks[i] <= 100`
- `1 <= cars <= 10^6`
