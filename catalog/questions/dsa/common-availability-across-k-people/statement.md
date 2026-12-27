Each of K people lists the stretches of time when they are free. `people[i]` is one person's list, written flat: the numbers come in pairs, a `start` and then an `end`. Both ends of a stretch count as free time.

A person's stretches may come in any order, and they may overlap one another.

<figure data-figure="question"></figure>

Return `true` if there is at least one moment when all K people are free, and `false` if there is none.

## Constraints

- `1 <= K <= 1000`, where K is the length of `people`
- Each `people[i]` has an even length from 2 to 2000, so each person has 1 to 1000 stretches
- The total number of stretches over all people is at most 100000
- `0 <= start <= end <= 10^9` for every stretch, and all times are integers
