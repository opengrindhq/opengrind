A rope holds `n` balloons in a row. Balloon `i` has the colour `colors[i]`, and taking it off the rope costs `needed_time[i]` seconds.

Bob wants the rope to be colourful: no two neighbouring balloons on the rope may share a colour. He may take off any balloons he likes, and each one costs its own time.

Return the least total number of seconds Bob needs to spend so that the rope is colourful.

## Constraints

- `n == colors.length == needed_time.length`
- `1 <= n <= 10^5`
- `1 <= needed_time[i] <= 10^4`
- `colors` contains only lowercase English letters
