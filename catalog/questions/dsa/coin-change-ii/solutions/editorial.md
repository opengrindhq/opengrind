## Use it or skip it, recursively

Go through the coin values in order. With coin `i` and `rest` left to pay, either never use coin `i` again and move to the next, or use it once more and stay on it. A remainder of 0 is one way; running out of coins or overshooting is none. Fixing the order means each combination is built once. Exponential time.

## The same recursion with a memo

The recursion only ever asks about a pair, a position in the coin list and a remaining amount. Cache each pair's answer and there are at most n × (amount + 1) of them. O(n · amount) time and space.

## Bottom-up table over coins and amounts

Fill `ways[i][a]`, the combinations of coins `i` onward that pay `a`: the count without coin `i`, `ways[i + 1][a]`, plus the count that uses it at least once, `ways[i][a - coin]`. Column 0 is all ones. O(n · amount) time and space.

## One row, coins in the outer loop

Each row only needs itself and the row below, so keep one array. Start with `ways[0] = 1`. For each coin, sweep `a` upward from the coin's value and add `ways[a - coin]`. Sweeping upward means `ways[a - coin]` already includes this coin, so it can be used again; putting coins in the outer loop means each combination is counted once.

On the first example, `amount = 6`, `coins = [1, 2, 4]`:

| After coin | ways[0..6] |
|---|---|
| (start) | 1, 0, 0, 0, 0, 0, 0 |
| 1 | 1, 1, 1, 1, 1, 1, 1 |
| 2 | 1, 1, 2, 2, 3, 3, 4 |
| 4 | 1, 1, 2, 2, 4, 4, 6 |

O(n · amount) time, O(amount) space.
