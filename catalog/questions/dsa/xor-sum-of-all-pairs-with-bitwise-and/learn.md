## Pattern

XOR over all pairs, one bit at a time: count the pairs that have a bit, and see that only odd or even matters. Then one XOR total for each array holds everything needed.

## Key insight

A pair has a bit only when both of its numbers have it. So the number of pairs with that bit is one count times the other, and it is odd only when both counts are odd. The XOR of an array has exactly the bits with an odd count. So the answer is the AND of the two XOR totals.

## Questions that lead there

1. Show `question`. How many pairs are there, and what do we do with their results?
2. What is the plainest way to get the answer? Show `every-pair`, then step through it. When does a product have a one in some place?
3. How many pairs would two arrays of 100,000 numbers make?
4. Does the 8s place of the answer depend on the 4s place of any number?
5. Look at one place only. If four products have a one there, what does XOR leave? What if five do?
6. Three numbers of the first array have the bit, and one number of the second does. How many pairs have it?
7. Show `one-bit`, then step through it. Why do the pairs that are left always form a full block?
8. When is one count times another odd? So do we need the counts themselves?
9. What does the XOR of a whole array tell you about each of its places?
10. Show `two-totals`, then step through it. Which places are green in both totals, and what are they in the answer?
11. What if the code walks the two arrays side by side? Show `by-position`, then step through it. How many pairs did it miss?

## Traps

- **Pairing the numbers by position.** Ask how many numbers of the second array each number of the first one meets. Let them run `trap-diagonal`.
- **Joining the two totals with OR.** Ask what one pair gives when only one of its numbers has the bit. Let them run `one-pair`.
- **Dropping repeated numbers first.** Two equal numbers cancel in a total, and one of them alone does not. Let them run `repeats`.
- **Taking the AND of each array.** A bit needs an odd count, not every number. Ask which bits are left when just one number lacks them. Let them run `reversed-roles`.

## Prerequisites

- Binary digits, and what AND and XOR do to them.
- Odd and even counts.
- One pass over a list with a running value.
