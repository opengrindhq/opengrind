We toss `n` coins, once each. Coin `i` lands heads with chance `prob[i]`, and no toss affects another.

Return the chance that exactly `target` of the coins land heads.

<figure data-figure="question"></figure>

An answer within 0.00001 of the true chance counts as correct.

## Constraints

- `1 <= prob.length <= 1000`
- `0 <= prob[i] <= 1`
- `0 <= target <= prob.length`
