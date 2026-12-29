Hamsters sit in a row. In the string `hamsters`, an `H` is a spot with a hamster and a `.` is an empty spot.

You may put food buckets on empty spots. A hamster is fed when a bucket is on the spot right next to it, on its left or on its right. One bucket feeds the hamsters on both sides of it.

<figure data-figure="question"></figure>

Return the fewest buckets that feed every hamster, or `-1` if no placement feeds them all. A row with no hamsters needs `0` buckets.

## Constraints

- `1 <= hamsters.length <= 10^5`
- Each character of `hamsters` is `H` or `.`.
