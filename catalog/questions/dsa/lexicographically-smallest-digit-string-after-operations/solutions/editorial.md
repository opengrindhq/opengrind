## Breadth-first search over the strings

The best string may lie behind a worse one. From `4807`, with `a = 3` and `b = 1`, making only moves that shrink the string ends at `0041`. The answer is `0016`. So we can't pick moves by how good they look.

The simplest safe way is to find every string we can reach. Keep a list that starts with `s`. Take the next string, make both moves on it, and add any result not seen before to the end. This is a breadth-first search, where each string is a node and each move is an edge.

Does it ever stop? Yes. A digit has only ten values, and a rotation comes full circle, so the moves must come back to strings already seen.

The picture below runs it on the fourth example. Watch the list: it grows to eight strings, and then nothing new joins.

<figure data-figure="every-string"></figure>

It is correct because it looks at every reachable string. When the list runs out, both moves from every string in it lead back into it.

### Cost

There are at most `n` rotations. Each rotation has at most ten amounts for the even positions and ten for the odd ones, so at most `100 × n` strings. Each has `n` digits to build and compare, so the time is O(n²). The list keeps them all, so the space is O(n²) too. For 100 digits that can be 10,000 strings.

## Try each reachable rotation with each reachable shift

The search found only eight strings in the fourth example. We can list them without searching, and without storing them.

The reason is that the order of moves hardly matters. An add gives the same amount to all the digits in one half of the positions, even or odd. A rotation moves each half as a whole. So any chain of moves ends as one rotation, one amount added to the even positions, and one added to the odd positions.

Which rotations and amounts can we reach? The picture below repeats each move on its own, for a string of 6 digits with `a = 4` and `b = 4`.

<figure data-figure="cycles"></figure>

Adding 4 reaches only the multiples of 2. In general, adding `a` reaches the multiples of `gcd(a, 10)`, where gcd is the greatest common divisor. Rotating by `b` reaches the multiples of `gcd(b, n)` in the same way.

One question is left: can the digits at even positions change?

- **When `b` is odd,** yes. One rotation puts them at odd positions. Add there, then keep rotating to any rotation you want. The two halves get their amounts separately.
- **When `b` is even,** no. Every rotation keeps an even position even, so the add never touches those digits.

So loop over the rotations, the even amounts and the odd amounts. Build each string and keep the smallest. The picture below does this on the fourth example. Its eight strings are the same eight the search found.

<figure data-figure="list-them"></figure>

### Why nothing is missed

Every chain of moves ends as one of these combinations, so no string is missed. Every combination we try can also be reached, so the answer is never too small.

Both limits matter. On the second example, `3210` with `b = 2`, shifting the even positions as well gives `0022`. Trying every rotation gives `0028`. Neither can be reached, and the answer is `1032`.

The opposite mistake is never shifting the even positions. On `12`, with `a = 2` and `b = 1`, that gives `10`, but the answer is `01`.

### Cost

There are at most `n` rotations and 100 pairs of amounts, and each string takes `n` steps to build. That is O(n²) time, the same growth as the search. The gain is space: only the current string and the best one are kept, so it is O(n). There is also no set of seen strings to maintain.
