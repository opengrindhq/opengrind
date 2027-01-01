## Pattern

Dynamic programming over differences. Each split is boiled down to one number, the sum from `nums1` minus the sum from `nums2`. Then a hash map counts how many splits ending at each index have each difference.

## Key insight

Two splits that end at the same index with the same difference stay equal whatever is taken next. So we never need the splits, only how many there are for each difference.

## Questions that lead there

1. Show `question`. Take the range from index 0 to index 1. How many ways can you pick, and which are good?
2. What one number tells you whether a split is good?
3. What does taking a number from `nums1` do to that number? And taking one from `nums2`?
4. How would you count with no cleverness at all? Show `every-split`, then step through it. What does one more index do to the last boxes?
5. At the last step, why are the two orange pairs the same?
6. So what do you need to remember about all the splits that end at one index?
7. Show `by-difference` and step through it. Where does a count go at the next index?
8. Which splits does a new index start, apart from the ones it makes longer?
9. Box 0 holds 2 at index 1. How much does the answer grow?

## Traps

- **Adding 1 for an index.** Ask: "Two good splits end here. How many is that?" Let them run `ways-not-ranges`.
- **Starting only at index 0.** Ask: "Can a range start in the middle?" Let them run `example-4`: the good split of indices 1 and 2 is missed.
- **Counting the empty range.** A count of 1 at difference 0 before anything is taken is not a good split. Let them run `min-differs`.
- **One split when both numbers are equal.** With two zeros, both choices land in box 0, and both count. Let them run `example-3`.
- **Writing into the row being read.** Each index needs a new row, or a count moves on twice. Let them run `example-4`.

## Prerequisites

- Counting with a hash map.
- Building each row of counts from the row before.
- Taking a remainder while adding.
