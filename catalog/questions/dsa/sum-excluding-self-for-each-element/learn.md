## Pattern

Work out what every answer shares once, then fix each answer with one small step.

## Key insight

Put each position's own number back into its sum, and every position has the same sum: the total of the whole list. So each answer is the total minus one number.

## Questions that lead there

1. Show `question`. For position 0, which numbers do you add up? And for position 1?
2. How would you fill the whole answer with no cleverness at all? Show `each-from-scratch`, then step through it.
3. How many additions is that for 100,000 numbers?
4. Look down one column of that grid. How many times was the same number added?
5. How do two rows differ? What would make every row the same?
6. If every row held the whole list, how many sums would you need to work out? Show `one-total` and step through its first pass.
7. The total has one number too many for row 0. How do you get rid of it? Step through the second pass.
8. What happens when the number you take out is negative?
9. What does this give for a list with one element?

## Traps

- **Subtracting before the total is finished.** Merging both passes into one leaves out the numbers after each position. Ask: "At position 0, what has your total seen so far?" Let them run `two-elements`.
- **Leaving the own number in.** Ask which number should be missing from the first answer. Let them run `example-1`.
- **Subtracting the wrong way round.** The element minus the total flips every sign. Let them run `two-elements`.
- **Skipping equal values as well as the own position.** Ask whether another 4 in the list still counts. Let them run `all-equal`.
- **A 32-bit total in C++ or Java.** Ask how large the total can get with 100,000 numbers of 100,000. Let them run `full-row`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running sum in a variable.
