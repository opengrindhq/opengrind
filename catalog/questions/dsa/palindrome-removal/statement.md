You are given a list of integers `arr`. In one move, you remove a block of neighbouring values that is a palindrome, which means it reads the same forwards and backwards. A single value counts as a palindrome.

After a move the gap closes, so the values on its two sides become neighbours.

Return the fewest moves that remove every value of `arr`.

<figure data-figure="question"></figure>

Values can repeat.

## Constraints

- `1 <= arr.length <= 100`
- `1 <= arr[i] <= 10000`
