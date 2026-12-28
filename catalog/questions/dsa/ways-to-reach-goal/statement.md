You stand on a number line that runs from 0 to `limit`, both ends included. You start on the spot `start`.

You are given a string `path` made only of the letters `l` and `r`. Each letter is one move: `l` steps one spot left and `r` steps one spot right.

To make a move list, delete any letters of `path`, or none, and keep the rest in their original order. Then walk the letters that are left. Two move lists are the same when they spell the same letters, even if they came from different places in `path`.

<figure data-figure="question"></figure>

Count the distinct move lists that take you from `start` to `goal` without ever stepping off the line. The empty move list counts when `start` equals `goal`. If no move list works, the count is 0.

The count can be very large, so return it modulo `1000000007`.

## Constraints

- `1 <= path.length <= 1000`
- Every character of `path` is `l` or `r`
- `1 <= limit <= 1000`
- `0 <= start <= limit`
- `0 <= goal <= limit`
