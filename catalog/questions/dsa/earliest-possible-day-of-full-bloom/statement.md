You have `n` flower seeds and want all of them in bloom as early as possible. Each seed must be planted first, and then it grows before it blooms.

- `plant_time[i]` is how many full days of work it takes to plant seed `i`. You can work on only one seed a day. The days spent on a seed don't have to be in a row, but it is planted only once all of them are done.
- `grow_time[i]` is how many full days seed `i` grows after it is planted. If its last day of planting is day `D`, it grows on the next `grow_time[i]` days. It blooms on the day after those, and stays in bloom.

<figure data-figure="question"></figure>

Work starts on day 0, and you may plant the seeds in any order.

Return the earliest day on which every seed is in bloom.

## Constraints

- `n == plant_time.length == grow_time.length`
- `1 <= n <= 10^5`
- `1 <= plant_time[i], grow_time[i] <= 10^4`
