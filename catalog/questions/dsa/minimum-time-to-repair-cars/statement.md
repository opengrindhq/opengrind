A garage has `cars` cars to repair and a crew of mechanics. Mechanic `i` has rank `ranks[i]`. A mechanic of rank `r` needs `r × n × n` minutes in total to repair `n` cars.

The mechanics all start at the same time and work side by side. Each car goes to one mechanic, and a mechanic may get no cars.

Share out the cars so that the last one is finished as early as possible. Return that time in minutes.

<figure data-figure="question"></figure>

## Constraints

- `1 <= ranks.length <= 10^5`
- `1 <= ranks[i] <= 100`
- `1 <= cars <= 10^6`
