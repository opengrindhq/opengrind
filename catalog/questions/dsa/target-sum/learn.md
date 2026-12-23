## Pattern

Subset-sum counting. The signs split the numbers into two sides, and the target fixes the plus side's total. Then a row of boxes counts the ways to make that total.

## Key insight

Call the plus side P and the minus side N. P + N is the total of the list, and P − N is the target. So 2P is the total plus the target, and P is the same for every pattern that works.

## Questions that lead there

1. Show `question`. How many ways are there to sign one number? And three numbers?
2. How would you count the patterns with no cleverness at all? Show `signs`, then step through it. What does one more number do to the bottom row?
3. Put the plus numbers on one side and the minus numbers on the other. What do the two sides always add up to?
4. What must the plus side less the minus side be? Show `split`, then step through it. How big is the plus side, and can it differ from one working pattern to another?
5. So what are we counting now, without any signs?
6. Keep one box for each total up to P. A new number goes on one side or the other. Which two counts make box `s`?
7. Show `boxes` and step through it. Why does each number go through the boxes from right to left? What does the second 1 find in box 1?
8. What does a zero do to each count? Show `zeros`, then step through it.

## Traps

- **An odd total plus target.** Ask: "Can the plus side be half of an odd number?" Let them run `parity-slip`.
- **Skipping zeros.** Ask: "How many signs can a zero take?" Let them run `zero-and-one`.
- **Counting ways to make the target itself.** Ask: "Is the plus side's total the target?" Let them run `negative-target`.
- **Filling from left to right.** A number then reads a box it has already changed, and is used twice. Let them run `many-ways`.
- **A target out of reach.** Ask: "What is the largest total any signs can give?" Let them run `below-minus-the-sum`: the plus side would be negative, so there is no table to fill.

## Prerequisites

- Recursion that tries two choices for each item.
- Filling a list of counts from earlier counts.
- Two equations with two unknowns.
