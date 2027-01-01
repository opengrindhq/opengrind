## Pattern

Count by kind of value, not by value. Then double the step, because every step is the same.

## Key insight

A value's partners depend only on how many of its bits are set, so `m + 1` counts replace `2^m`. The step between lengths never changes, so two equal jumps join into one twice as long.

## Questions that lead there

1. Show `question`. Why is the second array not good?
2. Take `m = 3` and `k = 1`. Which values can sit next to 001? Show `partners`, then step through it.
3. Compare the lines for 001, 010 and 100. What do they have in common?
4. A value has `r` set bits. In how many ways can a partner share exactly `k` of them? Where can the partner's other set bits go?
5. Suppose we know how many good arrays end at each kind of value. How do we add one more element? Show `one-more-element`, then step through it.
6. The last column counts arrays for one value of each kind. How do we get the total?
7. How many steps is that for 100,000 values? What is the same in every one of them?
8. How many ways are there from 001 to a value with one set bit, two places away? Show `two-jumps`.
9. With a grid for two places, how would you get one for four? Show `doubling`, then step through it.
10. Which jumps would you use for `n = 12`?

## Traps

- **Choosing the partner's other bits from all m places.** Ask: "If it lands on a bit this value has set, how many do they share now?" Let them run `example-1`: it gives 60, not 12.
- **Forgetting how many values each count stands for.** Let them run `example-2`: adding the bare counts gives 5, not 16.
- **One step too many.** Ask how many neighbouring pairs an array of n values has. Let them run `example-1`: crossing n places gives 24.
- **Giving every value the same number of partners.** Let them run `all-ones-only`: only 3 can sit next to 3, and every other value has no partner. The mistake gives 4, not 1.

## Prerequisites

- Bitwise AND, and counting the set bits of a number.
- C(a, b), the number of ways to choose `b` things from `a`.
- Building counts for one length from the counts for the length before.
