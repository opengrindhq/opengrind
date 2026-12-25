A country has `n` cities, numbered from `0` to `n - 1`. City `0` is the capital. The cities are joined by two-way roads that form a tree: there is exactly one route between any two cities. Each entry `roads[i] = [a, b]` is a road between cities `a` and `b`.

Every city has one representative and one car. All the representatives must get to the capital for a meeting.

A representative can drive their own city's car, or change cars in any city on the way and ride with others. A car holds at most `seats` people, the driver included. It burns one litre of fuel on every road it drives along. A car can wait in a city, or be left there.

<figure data-figure="question"></figure>

Return the least fuel, in litres, that brings every representative to the capital. The capital's own representative is already there, so with no roads the answer is `0`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the number of roads plus one
- `roads[i].length == 2`
- `0 <= a, b < n` and `a != b`
- The roads form a tree.
- `1 <= seats <= 10^5`
