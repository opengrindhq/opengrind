You are given two integer arrays of the same length, `target` and `arr`. Values may repeat.

In one move, you pick any run of one or more neighbouring items in `arr` and reverse it. You may make any number of moves, including none.

Return `true` if some moves turn `arr` into `target`, and `false` if none can.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `target.length == arr.length`
- `1 <= target.length <= 1000`
- `1 <= target[i], arr[i] <= 1000`
