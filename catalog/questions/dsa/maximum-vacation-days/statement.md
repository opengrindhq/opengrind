You plan a trip that lasts `k` weeks through `n` cities, numbered `0` to `n - 1`. You start in city `0` on the Monday morning of week `0`.

Each Monday morning, you either stay in your city or take one flight to another city. You then spend the whole week there. You can't fly on any other day.

- `flights[i][j]` is `1` when there is a direct flight from city `i` to city `j`, and `0` when there is not. A flight one way doesn't mean there is one back.
- `days[c][w]` is the most vacation days you may take in city `c` during week `w`.

Return the most vacation days you can take over all `k` weeks.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, k <= 100`
- `flights` is `n` by `n`, and every entry is `0` or `1`
- `flights[i][i] == 0` for every `i`, but you may always stay
- `days` is `n` by `k`
- `0 <= days[c][w] <= 7`
