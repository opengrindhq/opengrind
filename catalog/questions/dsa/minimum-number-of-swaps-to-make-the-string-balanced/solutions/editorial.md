## Search over swaps

Each arrangement of the brackets is a state, and one swap moves from a state to another. Searching breadth first from the start gives the fewest swaps to reach a balanced string. This is correct, but the number of arrangements is the number of ways to place the opening brackets, which grows very fast. It only works for about twenty characters.

## Count the unmatched closers

Scan once, keeping `depth`, the number of opening brackets still waiting for a partner. An opening bracket adds one to `depth`. A closing bracket takes one away when `depth` is above zero. A closing bracket that finds `depth` at zero has no partner before it. Count those as `unmatched`.

One swap can take an opening bracket from after the unmatched closers and put it in front of two of them. So each swap fixes two unmatched closing brackets. The answer is `(unmatched + 1) // 2`: half the count, rounded up for an odd leftover.

This takes one pass and constant space, so O(n) time and O(1) space.

Take example 1, `[]][][`:

| Index | Character | Depth before | Unmatched after |
|---|---|---|---|
| 0 | `[` | 0 | 0 |
| 1 | `]` | 1 | 0 |
| 2 | `]` | 0 | 1 |
| 3 | `[` | 0 | 1 |
| 4 | `]` | 1 | 1 |
| 5 | `[` | 0 | 1 |

One unmatched closer, so the answer is `(1 + 1) // 2 = 1`. Swapping index 2 with index 5 gives `[][[]]`, which is balanced.
