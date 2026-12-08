## Pattern

Scan a sorted list once, while tracking how far the sums already reach. When the list cannot reach the next gap, add the gap itself.

## Key insight

If every value from 1 to `missing - 1` can be made, then the list's next number helps only if it is no bigger than `missing`. When it is not, the cheapest fix is to add `missing` itself. That doubles the range, so there are only about 31 patches at most.

## Questions that lead there

1. If every value up to some k is made, what is the first value you cannot make?
2. When the next list number is at most that value, what range do the sums cover afterwards?
3. When it is bigger, which single added number closes the gap, and why not a smaller one?
4. After adding that number, how far does the covered range now reach?
5. Why does the answer never need more than about 31 patches for a limit under 2^31?

## Traps

- **Ignoring the list.** Ask: "Which numbers in the list already help before you add anything?" Let them run `gap-after-one`.
- **A gap that grows past 32 bits.** Ask: "How large can the missing value get when it doubles near the limit?" Let them run `top-end`.
- **Refusing a number equal to the gap.** Ask: "If the list has exactly the value you are missing, must you still add it?" Let them run `powers-of-two`.

## Prerequisites

- Subset sums, and why each number is used at most once.
- Integers near 2^31, and what happens when a value doubles past that.
