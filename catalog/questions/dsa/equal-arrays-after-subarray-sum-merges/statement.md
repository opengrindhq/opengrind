You are given two arrays of positive integers, `a` and `b`. Values may repeat.

In one move, pick a block of neighbouring elements in either array and replace it with a single element, the sum of that block. You may make any number of moves, on either array, in any order.

<figure data-figure="question"></figure>

Return the largest length the two arrays can have once they are equal. If they can never be made equal, return `-1`.

## Constraints

- `1 <= a.length, b.length <= 10^5`
- `1 <= a[i], b[j] <= 10^4`
