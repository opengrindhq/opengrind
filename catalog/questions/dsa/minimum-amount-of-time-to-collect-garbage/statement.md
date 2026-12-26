A street has `n` houses in a row, numbered from 0. The string `garbage[i]` lists the bags at house `i`, one letter per bag: `M` for metal, `P` for paper, `G` for glass. Driving from house `i` to house `i + 1` takes `travel[i]` minutes.

There are three trucks, one for each kind of garbage. Each truck starts at house 0 and drives forward only, as far as it needs to. It picks up only its own kind, and each bag takes 1 minute. A truck doesn't have to drive back.

Only one truck works at a time. While one is driving or picking up bags, the other two wait.

<figure data-figure="question"></figure>

Return the least number of minutes needed to collect all the garbage.

## Constraints

- `2 <= garbage.length <= 10^5`
- `1 <= garbage[i].length <= 10`, and each letter is `M`, `P` or `G`.
- `travel.length == garbage.length - 1`
- `1 <= travel[i] <= 100`
