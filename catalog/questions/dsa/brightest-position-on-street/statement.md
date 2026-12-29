A street has some lamps, given as two lists of the same length. Lamp `i` stands at spot `positions[i]`, and its light reaches `ranges[i]` spots to each side.

So lamp `i` lights every integer spot from `positions[i] - ranges[i]` to `positions[i] + ranges[i]`, both ends included. A lit spot can be negative.

Return the spot that is lit by the most lamps. If several spots tie, return the smallest one.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= positions.length == ranges.length <= 10^5`
- `0 <= positions[i] <= 10^6`
- `0 <= ranges[i] <= 10^6`
