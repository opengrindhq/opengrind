You have an empty stack and a stream of the integers from 1 to `n`, which you read in order. There are two moves:

- Push: take the next number from the stream and put it on top of the stack.
- Pop: remove the number on top of the stack.

Build `target` on the stack, reading from the bottom to the top. Stop as soon as the stack equals `target`: read no more numbers and make no more moves.

A popped number can't be read again, so exactly one list of moves builds `target`.

Return the moves you made, in order, as a list of the strings `"Push"` and `"Pop"`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length <= 100`
- `1 <= n <= 100`
- `1 <= target[i] <= n`
- `target` is strictly increasing.
