## Pattern

Find the range of sums each list can make, then take the first sum in both ranges.

## Key insight

A list with a blank can make its least sum and every sum above it. A list with no blanks has one sum and can't move. So only a stuck list can make the answer impossible. When both lists have blanks, the larger least sum works for both.

## Questions that lead there

1. Show `question`. What may change in these lists, and what may not?
2. Could you try every filling? How many values can one blank take?
3. What is the smallest sum `nums1` can have?
4. Which other sums can it have? Show `every-sum`. Is any sum above the least one skipped?
5. What if a list has no blanks at all?
6. Show `both-can-grow`, and step up to the last count. Can the answer be smaller than the longer bar?
7. How does the shorter bar catch up? Step to the end.
8. Now `nums2` has no blanks. Show `stuck-too-low`, then step through it. Why can't the sums match?
9. When does a stuck list still give an answer? Show `stuck-in-reach`, then step through it.
10. What is left to check when neither list has a blank?

## Traps

- **Always taking the larger least sum.** Ask: "Can the list with no blanks reach that sum?" Let them run `fixed-side-short`.
- **Checking only one of the two lists for being stuck.** Ask what happens when the lists swap places. Let them run `fixed-side-short-mirror`.
- **Counting a blank as nothing.** Ask: "What is the least a blank can hold?" Let them run `both-blank`.
- **Refusing a stuck sum that equals the other list's least.** Ask whether every blank may hold a 1. Let them run `tight-boundary`.
- **Adding in 32 bits.** In C++ and Java the sum overflows. Ask how large a sum can get. Let them run `zeros-against-limit`.

## Prerequisites

- Adding up a list and counting items in one pass.
- The range of a 32-bit integer.
