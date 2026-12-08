A garden bed needs `n` flower seeds planted, and each seed then grows before it blooms. You are given two lists of the same length:

- `plant_time[i]` is the work, in days, that seed `i` takes to plant. You can put one day of work into one seed per day. The work can be spread over days with gaps, but the seed only counts as planted once its work total reaches `plant_time[i]`.
- `grow_time[i]` is how long seed `i` spends growing once it is planted, in days.

If the last planting day of a seed is day `D`, it grows on the next `grow_time[i]` days, and it is blooming from the day after that. Work starts on day 0, and the order in which you plant is up to you.

Report the first day on which all flowers are in bloom.

## Constraints

- `n == plant_time.length == grow_time.length`
- `1 <= n <= 10^5`
- `1 <= plant_time[i], grow_time[i] <= 10^4`
