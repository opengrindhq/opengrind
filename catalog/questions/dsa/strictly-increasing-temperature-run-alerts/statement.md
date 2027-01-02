You get a list of temperature readings, in the order they were taken. Position `i` fires an alert when the five readings at positions `i - 4` through `i` are strictly increasing: each one is higher than the one before it. An equal reading is not higher. Positions start at 0, so position `i` can only fire once `i` is at least 4.

Return the positions where an alert fires, in increasing order. Return an empty list if none does.

<figure data-figure="question"></figure>

## Constraints

- `1 <= temps.length <= 10^5`
- Each reading is an integer, and readings can repeat.
- `-10^4 <= temps[i] <= 10^4`
