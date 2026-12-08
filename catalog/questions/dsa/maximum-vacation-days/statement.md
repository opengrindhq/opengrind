You plan a trip that lasts `k` weeks through `n` cities, numbered from `0` to `n - 1`. You start in city `0` on the Monday morning of week 0.

Each week begins on a Monday morning. That morning you may take one flight, to a city with a direct flight from the city you are in, or you may stay where you are. Flights can only be taken on those Monday mornings, and no more than one per week.

`flights[i][j]` is `1` when there is a direct flight from city `i` to city `j`, and `0` when there is not. Every `flights[i][i]` is `0`, since staying put is not a flight.

For each city and week, `days[c][w]` is the most vacation days you may take in city `c` during week `w`. You spend the whole week in the city you are in after that Monday. Days you don't take as vacation are spent working and don't count.

Return the most vacation days you can take across all `k` weeks.

## Constraints

- `1 <= n, k <= 100`
- `flights` is `n` by `n`, and every entry is `0` or `1`
- `flights[i][i] == 0` for every `i`
- `days` is `n` by `k`
- `0 <= days[i][j] <= 7`
