You are given `n` symbols, each with a probability of occurring. Build a prefix-free binary code for every symbol: each symbol gets a string made of the letters A and B, and no symbol's string may be the start of another symbol's string.

Sending A takes 1 unit of time and sending B takes 2 units. The time of a symbol is the total time of its string. The expected time is the sum, over all symbols, of the symbol's probability times its time.

Return the least expected time over all valid codes, rounded to 5 decimal places.

## Constraints

- `2 <= probs.length <= 50`
- `0 <= probs[i] <= 1`
- The probabilities sum to 1.
