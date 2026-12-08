A street has `n = garbage.length` houses in a row, numbered from 0. House `i` has bags of garbage listed in `garbage[i]`: each letter is one bag, `M` for metal, `P` for paper or `G` for glass. Collecting one bag takes one minute.

The road from house `i` to house `i + 1` takes `travel[i]` minutes to drive.

Three trucks work the street, one for each kind of garbage. Each truck starts at house 0 and moves forward through the houses in order. A truck does not have to stop at every house, and once it has collected its last bag it stops and does not drive back. Only one truck can move or collect at a time, so the minutes of all three trucks add up.

Return the least total number of minutes needed to collect every bag.

## Constraints

- `2 <= garbage.length <= 10^5`
- `1 <= garbage[i].length <= 10`, and each letter is `M`, `P` or `G`.
- `travel.length == garbage.length - 1`
- `1 <= travel[i] <= 100`
