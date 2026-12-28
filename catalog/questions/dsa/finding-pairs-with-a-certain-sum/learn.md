## Pattern

A hash map from each value to the number of positions that hold it, kept up to date as the array changes.

## Key insight

For a total and one value of the first array, only one partner value will do. So a count needs one number for each value: how many positions of the second array hold that partner. An add changes just two of those numbers.

## Questions that lead there

1. Show `question`. Which pairs add up to 7? Count them by position.
2. How would you answer a count with only the two arrays? Show `every-sum`, then step through it.
3. Look at the second grid. How much of the work is the same as in the first?
4. How many sums is one count when the arrays hold 1,000 and 100,000 values?
5. The total is 7, and you hold a 4 from the first array. What must its partner be? Did you have any choice?
6. Two 4s on the left, two 3s on the right. How many pairs is that? Show `joined`, one group at a time.
7. So what is the only thing you ever ask about a value in the second array? What could you store to have it ready?
8. Show `lookups`, then step through it. What happens when no position holds the partner?
9. Now an add turns a 1 into a 2. Which stored numbers are wrong now? Show `one-move`, then step through it.
10. Why do we still keep the second array, when a count never reads it?
11. Why go through the first array and look up in the second, and not the other way round?

## Traps

- **Counting a repeated value once.** Ask how many pairs `[1, 1]` and `[2]` make for a total of 3. Let them run `repeat-in-nums1`.
- **Leaving the old value's count alone.** Ask how many positions still hold the old value after an add. Let them run `adds-then-count`.
- **Changing the counts but not the array.** Ask what the next add to the same position will read. Let them run `repeated-adds`.
- **Walking the second array's values on a count.** The answers are right, but there can be 100,000 of them. Ask which array is the short one.

## Prerequisites

- Hash maps, and what a lookup costs.
- Counting how often each value appears in an array.
- A class that keeps its state from one call to the next.
