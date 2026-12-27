## Pattern

Count what each value adds to the total, instead of building every group. Sorting makes that count a power of two.

## Key insight

The sum of all widths is every group's largest value, minus every group's smallest. In sorted order, the value at index `i` is the largest in `2^i` groups and the smallest in `2^(n-1-i)`.

## Questions that lead there

1. Show `question`. Which values of a subsequence decide its width? Does their order matter?
2. How many subsequences do 100,000 values have? Can we list them?
3. If order doesn't matter, what may we do to the array first?
4. Fix a smallest and a largest value. Which other values can join without changing the width? Show `every-pair`, then step through it.
5. How many pairs is that for 100,000 values?
6. The width is a subtraction. Can we add up the largest values and the smallest values apart from each other?
7. Take one value in sorted order. Which values can join it if it must stay the largest? Show `doubling`, then step through it.
8. How many groups is it the smallest of?
9. So what does one value add to the total? Show `value-walk`, then step through it.
10. What happens to a group with only one value?
11. What if two values are equal? Which one counts as the largest?

## Traps

- **Skipping the sort.** Ask: "Can 5 only be the largest on its own here?" Let them run `unsorted-trap`.
- **Counting only the bare pairs.** The values between the ends can join too. Let them run `three-values`.
- **An exponent one too big.** The last value has nothing after it, so it is the smallest in one group. Let them run `single-value`.
- **A negative remainder.** Once the powers are reduced, a difference can go below zero. In Java, C++ and JavaScript the remainder can then stay negative. The tests may not catch it, so ask: "What if the reduced count for the largest is the smaller number?"
- **Worrying that sorting breaks the subsequences.** Ask whether a width changes when the same values are read in another order.

## Prerequisites

- Sorting an array.
- Counting choices: `k` items, each in or out, make `2^k` groups.
- Taking remainders as you add and multiply.
