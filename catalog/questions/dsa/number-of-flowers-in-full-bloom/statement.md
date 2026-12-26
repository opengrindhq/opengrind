You have `flowers`, a list of `[start, end]` pairs. Each flower is in full bloom on every day from `start` to `end`, and both of those days count. Two flowers can have the same days, and each one counts.

You also have `people`, a list of arrival days, in any order. For each person, count the flowers in full bloom on their day. Return the counts in the same order as `people`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= flowers.length <= 5 * 10^4`
- `flowers[i].length == 2`
- `1 <= start <= end <= 10^9` for every flower
- `1 <= people.length <= 5 * 10^4`
- `1 <= people[i] <= 10^9`
