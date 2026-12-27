You get a row of heights, `arr`, and an integer `d`. A walk starts at any index and moves by jumps.

From index `i` you may jump left or right to index `j` when all of these hold:

- `j` is inside the row and at most `d` steps from `i`.
- `arr[j]` is strictly less than `arr[i]`.
- Every height between `i` and `j` is also strictly less than `arr[i]`.

So a height equal to `arr[i]` blocks a jump, just as a taller one does.

<figure data-figure="question"></figure>

Return the most indices one walk can visit, counting the index it starts on.

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 10^5`
- `1 <= d <= arr.length`
