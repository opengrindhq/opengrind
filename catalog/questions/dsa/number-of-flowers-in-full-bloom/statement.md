You have `flowers`, a list of `[start, end]` pairs. Each flower is in full bloom on every day from `start` to `end`, and both of those days count.

You also have `people`, a list of arrival days. For each person, count how many flowers are in full bloom on that person's arrival day. Return the counts in the same order as `people`.

## Constraints

- `1 <= flowers.length <= 5 * 10^4`
- `flowers[i].length == 2`
- `1 <= start <= end <= 10^9` for every flower
- `1 <= people.length <= 5 * 10^4`
- `1 <= people[i] <= 10^9`
