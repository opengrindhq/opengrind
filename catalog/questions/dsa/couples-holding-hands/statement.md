A row of seats holds `n` couples, two people each, so the row has `2n` seats. The seats are grouped into pairs: seats 0 and 1 form the first pair, seats 2 and 3 form the second, and so on. A couple is settled when both of its people sit in the same pair, in either order.

<figure data-figure="question"></figure>

The people are numbered from 0 to `2n - 1`, and people `2c` and `2c + 1` are the two members of couple `c`.

Given `row`, where `row[i]` is the person sitting in seat `i`, return the fewest swaps needed to settle every couple. A swap exchanges the people in any two seats.

## Constraints

- `row.length` is even and `4 <= row.length <= 60`
- `0 <= row[i] < row.length`
- Every value in `row` is different.
