A circular track has `n` sectors, numbered from 1 to `n`. Moving forward goes from sector 1 to sector 2, and so on up to sector `n`. After sector `n` comes sector 1 again.

A runner follows a list of checkpoints, `rounds`. The runner starts at sector `rounds[0]`. Then, for each later checkpoint in turn, the runner moves forward, one sector at a time, until it reaches that checkpoint.

The starting sector counts as one visit. After that, every sector the runner moves onto counts as one more visit. A checkpoint where one leg ends and the next begins counts once, not twice.

<figure data-figure="question"></figure>

Return every sector with the most visits, in ascending order.

## Constraints

- `2 <= n <= 100`
- `2 <= rounds.length <= 101`
- `1 <= rounds[i] <= n`
- `rounds[i] != rounds[i + 1]`
