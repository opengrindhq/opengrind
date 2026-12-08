You stand on a number line that runs from 0 to `limit`, both ends included. You start on the spot `start`.

You are given a string `path` made only of the letters `l` and `r`. Each letter is one move: `l` steps one spot to the left and `r` steps one spot to the right.

A move list is a subsequence of `path`: you delete zero or more letters and keep the rest in their original order. Two move lists are the same when they spell the same letters, even if they were picked from different places in `path`.

Count the distinct move lists that take you from `start` to `goal` without ever stepping off the line. The empty move list counts when `start` equals `goal`. Return the count modulo 1000000007.

## Constraints

- `1 <= length of path <= 1000`
- Every character of `path` is `l` or `r`
- `1 <= limit <= 1000`
- `0 <= start <= limit` and `0 <= goal <= limit`
