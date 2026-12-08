## Count sequences by recursion

Every sequence that adds up to the target starts with some number from `nums`. Try each one as the first piece, subtract it from the target, and count the sequences for what is left. A total of zero has exactly one way, the empty sequence. This is correct, and it is easy to write.

But the same smaller totals come up again and again, and each sequence is visited one by one. The work grows with the answer, which can reach billions, so it is far too slow for many inputs. Its recursion can also reach the target's depth.

## Keep a count for every total

Let `ways[t]` be the number of sequences that add up to `t`. There is one way to make 0, the empty sequence, so `ways[0] = 1`. For each total `t` from 1 up to the target, a sequence that adds up to `t` ends with some number `x`, and the rest of it adds up to `t - x`. So add `ways[t - x]` for every `x` in `nums` that is at most `t`.

Each total is worked out once and then reused. With `n` numbers and a target of `T`, that is O(n * T) time and O(T) space.

## Walkthrough

Take example 1: `nums = [2, 3, 5]`, `target = 8`. The table fills in order:

| t | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|---|
| ways[t] | 1 | 0 | 1 | 1 | 1 | 3 | 2 | 5 | 6 |

For t = 8, the sequences end in 2, 3 or 5, so ways[8] = ways[6] + ways[5] + ways[3] = 2 + 3 + 1 = 6.
