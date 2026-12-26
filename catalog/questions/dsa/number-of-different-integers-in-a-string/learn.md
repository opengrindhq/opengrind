## Pattern

Read the runs out of a string, give each integer a single spelling, then count the different spellings with a hash set.

## Key insight

One integer can be written in many ways, but only leading zeros make the difference. Drop them, and two runs are the same integer exactly when they are the same text. A set then keeps one copy of each.

## Questions that lead there

1. Show `question`. Where does each run start, and what ends it?
2. What ends the last run, when no letter comes after it?
3. How would you count the different integers with only a list? How many comparisons is that for 277 different integers, the most that 1,000 characters can hold?
4. What could you keep instead, so that a repeat changes nothing? Show `repeats`, then step through it. When does the set grow?
5. Will the runs as written do? Show `as-written`, then step through it. Why is the count too high?
6. What can you remove from a run without changing its value?
7. Show `strip-zeros`, then step through it. What is different at the last run?
8. What should be left of a run that is all zeros? Show `all-zeros`, then step through it.
9. Why is it better to compare text than to turn each run into a number?

## Traps

- **Comparing the runs as written.** Ask whether 00 and 0 are different integers. Let them run `trap-leading-zeros`.
- **Counting runs instead of integers.** Ask what a repeat should do to the count. Let them run `repeat-runs`.
- **Dropping every zero.** Ask whether 10 and 1 are the same integer. Let them run `inner-zeros`.
- **Skipping a run that is all zeros.** Ask whether 0 is an integer that counts. Let them run `zero`.
- **Missing the run at the end.** A word can end on a digit, with no letter after it. Let them run `one-digit`.

## Prerequisites

- Scanning a string with an index.
- Sets: adding an item, and reading the size.
