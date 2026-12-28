A one-way road has points numbered from `1` to `n`. A taxi starts at point `1` and only drives toward point `n`.

Passengers are waiting along the road. Each entry `rides[i] = [start, end, tip]` is one passenger, going from point `start` to point `end`. Carrying them earns `end - start + tip` dollars: the distance, plus the tip.

<figure data-figure="question"></figure>

The taxi carries at most one passenger at a time. It can drop off one passenger and pick up another at the same point. It can turn passengers down, and drive any stretch empty for no pay.

Return the most money the taxi can earn. The rides come in no particular order, and two of them may be the same. The total can be larger than a 32-bit integer holds.

## Constraints

- `1 <= n <= 10^5`
- `1 <= rides.length <= 3 * 10^4`
- `rides[i].length == 3`
- `1 <= start < end <= n`
- `1 <= tip <= 10^5`
