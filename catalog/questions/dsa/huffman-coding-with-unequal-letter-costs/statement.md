You have `n` symbols. `probs[i]` is the probability that symbol `i` is the one to be sent.

Give every symbol a code: a string made of the letters A and B. No code may be the start of another code, so `A` and `AB` can't be used together. Codes may have different lengths.

Sending an A takes 1 unit of time and sending a B takes 2. A code's time is the total for its letters. The expected time is the sum, over all symbols, of the symbol's probability times its code's time.

<figure data-figure="question"></figure>

Return the smallest expected time any valid set of codes can reach, rounded to 5 decimal places.

## Constraints

- `2 <= probs.length <= 50`
- `0 <= probs[i] <= 1`
- The probabilities sum to 1. They may repeat and may come in any order.
