## Try every coin first, recursively

To pay an amount, try each coin that fits as the first one, pay the rest the same way, and keep the smallest total. 0 takes no coins; an amount nothing fits into can't be paid. This explores every order of every combination: exponential time.

## Recursion with memoization

Different orders reach the same remainder, and the best way to pay a remainder doesn't depend on the path. Remember each remainder's answer, including "can't be paid". There are amount + 1 remainders, each trying every coin once: O(amount · n) time, O(amount) space.

## Bottom-up table over amounts

Make `best` of size amount + 1, filled with a value meaning unreachable (amount + 1 works, since no answer needs more than amount coins), and set `best[0] = 0`. For each amount from 1 upward and each coin that fits, `best[a] = min(best[a], best[a - coin] + 1)`.

With `coins = [1, 3, 4]` and `amount = 6`, where taking the biggest coin first gives 4 + 1 + 1:

| Amount | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|---|
| Fewest coins | 0 | 1 | 2 | 1 | 1 | 2 | 2 |

`best[6]` comes from `best[3] + 1`: 3 + 3. O(amount · n) time, O(amount) space.

## Breadth-first search over amounts

Each amount is a node and paying one coin is an edge. Search level by level from the amount down to 0, marking amounts as seen when queued. The level at which 0 is reached is the answer; it can stop early. The same O(amount · n) worst case.
