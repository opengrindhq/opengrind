## Try every pair on every turn

On each turn, try every pair of numbers still left. Score it as the turn number times the gcd, add the best total the rest of the game can give, and keep the largest total over all the choices. Every order of pairs is a legal game, so checking them all is correct. The search simply explores every order, which is far too many once the list is large. Time is `O((2n)! / 2^n)` and space is `O(n)`, where the list has 2n numbers. This is too slow for the largest inputs: fourteen numbers have far too many orders to finish within the limit.

## Best score for every set of removed numbers

The state of a game is the set of numbers already removed. The turn number follows from the count of removed numbers: it is half that count plus one. What the rest of the game can earn depends only on which numbers are gone, so each set needs its best total stored just once. Start with the empty set at score 0. For each reachable set, try every pair still left. The set with that pair added gets the old score plus this turn's gcd times the turn number, if that beats what is already stored. The full set holds the answer. This is correct because the future from a set does not depend on how the set was reached. Time is `O(4^n · n^2)` and space is `O(4^n)`, where the list has 2n numbers. For 14 numbers that is 16,384 sets.

Walkthrough of Example 1, with `nums = [6, 10]`:

| Step | Removed set | Turn | Score |
|---|---|---|---|
| Start | none | 1 | 0 |
| Pair 6 and 10 | both | 1 | 0 + 1 × gcd(6, 10) = 2 |

The full set holds 2, which is the expected output.
