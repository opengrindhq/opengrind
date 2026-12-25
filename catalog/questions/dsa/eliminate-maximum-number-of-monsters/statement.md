A row of `n` monsters is walking towards your city. Monster `i` starts `dist[i]` kilometres away and walks at a steady `speed[i]` kilometres per minute. It gets in the moment its distance reaches zero, which can be partway through a minute.

<figure data-figure="question"></figure>

Your cannon fires once at the start of each minute: at minute 0, minute 1, minute 2 and so on. Each shot destroys one monster of your choice, however far away it is. The game ends the moment any monster gets in. If a monster gets in at the same instant as a shot, that shot is lost.

Return the largest number of monsters you can destroy before the game ends. If you can destroy them all, return `n`.

## Constraints

- `dist.length == speed.length == n`
- `1 <= n <= 10^5`
- `1 <= dist[i], speed[i] <= 10^5`
