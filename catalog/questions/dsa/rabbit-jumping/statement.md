There are `n` carrots in a row, numbered 1 to `n`. Each rabbit has a jumping factor, and the list `factors` holds them, one for each rabbit.

A rabbit with factor `a` starts just before carrot 1 and moves `a` carrots with every jump. It eats each carrot it lands on: carrot `a`, then `2a`, then `3a`, and so on, as long as that number is at most `n`.

Return how many carrots no rabbit eats.

<figure data-figure="question"></figure>

Two rabbits may land on the same carrot, and it is still one eaten carrot. Factors can repeat, and they come in any order.

## Constraints

- `1 <= n <= 3000`
- `1 <= k <= 3000`, where `k` is the length of `factors`
- `1 <= factors[j] <= n` for every rabbit `j`
