A rope holds `n` balloons in a row. Balloon `i` has the colour `colors[i]`, and taking it off the rope costs `needed_time[i]` seconds.

<figure data-figure="question"></figure>

Bob wants no two neighbouring balloons to share a colour. He may take off any balloons, one at a time. The balloons left keep their order, and two of them become neighbours when every balloon between them is gone.

Return the least total number of seconds Bob needs. If the rope already has no two neighbours alike, that is `0`.

## Constraints

- `n == colors.length == needed_time.length`
- `1 <= n <= 10^5`
- `1 <= needed_time[i] <= 10^4`
- `colors` contains only lowercase English letters
