Each of K people has a list of stretches of time when they are free. Their list is flat: the numbers come in pairs, `start` then `end`. Each pair is a closed stretch, so both of its ends count as free. A person's stretches may overlap one another, and they may come in any order.

Return `true` if there is at least one moment when all K people are free at the same time, and `false` otherwise. All times are whole numbers.

## Constraints

- `1 <= K <= 1000`, where K is the length of `people`
- Each `people[i]` has an even length from 2 to 2000, so each person has 1 to 1000 stretches
- The total number of stretches over all people is at most 100000
- `0 <= start <= end <= 10^9` for every stretch
