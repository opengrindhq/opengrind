People stand in a single line, numbered from `1` to `n`. Person `1` starts out holding a pillow. Each second, whoever holds it hands it to a neighbour in the line. The pillow travels toward person `n`, and when it reaches the last person it turns around and travels back toward person `1`, turning again at each end.

<figure data-figure="question"></figure>

Given `n` and `time`, report which person has the pillow once `time` seconds have passed.

## Constraints

- `2 <= n <= 1000`
- `1 <= time <= 1000`
