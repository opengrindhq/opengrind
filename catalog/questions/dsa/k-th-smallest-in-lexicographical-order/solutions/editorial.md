## Walk the dictionary order one number at a time

Start at 1 and step to the next number in dictionary order, `k - 1` times. From a number `x`, if `10x` is at most `n`, the next number is `10x`, its first child. Otherwise the next number is `x + 1`, its next sibling. If `x` has no sibling left, climb up by dropping digits first, then add one and drop any trailing zeros.

Each step is constant work, so this is correct. But `k` can be a billion, so it is far too slow.

## Count whole blocks and skip them

Think of each number as the root of a block: every number that starts with its digits. In dictionary order, a number comes first, and then its whole block follows.

Keep a current prefix `cur`, starting at 1, with `k - 1` moves still to make. For `cur`, count how many numbers from 1 to `n` start with it. The numbers that start with `cur` form ranges: `cur` on its own, then `10·cur` to `10·cur + 9`, then `100·cur` to `100·cur + 99`, and so on. Cap each range at `n`, and add up the sizes. Call the total `steps`.

- If `steps` is at most the moves left, the whole block of `cur` comes before the answer. Skip it: move to `cur + 1` and use up `steps` moves.
- Otherwise the answer starts with `cur`, so go one digit deeper, to `10·cur`, and use one move.

Walk through example 1, `n = 15`, `k = 9`. Start at `cur = 1` with 8 moves left. The block of 1 holds 1 and 10 to 15, which is 7 numbers. Since 7 is at most 8, skip it: `cur = 2` with 1 move left. The block of 2 is just 2, which is 1 number, at most 1, so skip it: `cur = 3` with no moves left. The answer is 3.

Each count takes O(log n) ranges, and the walk goes down at most about nine digit levels and across each level once, so the whole method is O(log^2 n) time and O(1) space.
