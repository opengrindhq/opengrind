Design a data structure that keeps `n` stacks inside one array of `s` slots. The stacks are numbered `0` to `n - 1`, and each slot holds one value. Any stack may use any free slot.

Implement the class `NStacks`:

- `NStacks(n, s)` makes `n` empty stacks that share `s` free slots.
- `push(x, m)` puts the value `x` on top of stack `m` and returns `true`. If no slot is free, it changes nothing and returns `false`.
- `pop(m)` removes the top value of stack `m` and returns it. If stack `m` is empty, it returns `-1`. The slot that held the value is free again.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= s <= 1000`
- `1 <= x <= 10^5`
- `0 <= m <= n - 1`
- At least one and at most `10^5` calls are made to `push` and `pop`.
