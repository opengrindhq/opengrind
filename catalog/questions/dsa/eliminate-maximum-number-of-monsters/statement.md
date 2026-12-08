A row of `n` monsters is heading for your city. Monster `i` starts `dist[i]` kilometres away and walks at a steady `speed[i]` kilometres per minute. It reaches the city the instant its distance hits zero, which can happen partway through a minute.

Your cannon fires at the start of each minute: at minute 0, then minute 1, minute 2, and so on. Each shot destroys one monster of your choice. The game ends the moment any monster gets in. If an arrival and a shot share the same instant, the shot is lost.

Return the largest number of monsters you can destroy before the game ends. If you can destroy all of them, return `n`.

## Constraints

- `dist.length == speed.length == n`
- `1 <= n <= 10^5`
- `1 <= dist[i], speed[i] <= 10^5`
