## Pattern

Dynamic programming where the state is a digit: ten slots, one for each digit from 0 to 9.

## Key insight

A new number can follow an earlier one only through a digit they share. Of all the chains that end in a number with that digit, only the longest is of use. So one slot for each digit is enough: the longest chain so far that ends in a number containing it. A new number reads the slots of its own digits, adds one to the largest, and writes the result back to those slots.

## Questions that lead there

1. Show `question`. Which numbers can you keep, so that any two now side by side share a digit? Can the 7 join any of the others?
2. What if you keep every number that fits the last one kept? Show `greedy`, then step through it. What did keeping the 13 cost?
3. Every chain ends at some number. For one position, which earlier numbers could come right before it?
4. Show `every-pair`, then step through it. Before each step, ask whether the two numbers share a digit, and what the new best will be.
5. How many pairs is that for 100,000 numbers?
6. Take the 51. Through which digits can an earlier number come right before it? Of all the chains that end in a number with a 5, which one does it want?
7. So what is worth remembering, and how many values is that?
8. Show `one-pass`, then step through it. Before each step, ask which slots will be green, and what will be written in them. Why can the 51 replace both the 1 and the 2 it read?
9. How many digits can one number have, and what does that make the work for each number?

## Traps

- **Keeping every number that fits the last one kept.** Ask whether taking a number can block better ones after it. Let them run `greedy-trap`.
- **Matching last digits only.** Ask whether 12 and 21 can sit side by side. Let them run `last-digit-trap`.
- **Writing a slot before all are read.** Ask what the second 1 of 11 would read. Let them run `disjoint-pairs`.
- **Forgetting that 0 is a digit.** Ask what 1000 and 2000 share. Let them run `example-3`.
- **Returning the last length made.** Ask where the longest chain has to end. Let them run `example-1`.

## Prerequisites

- Subsequences: skipping numbers while keeping the order.
- Reading the digits of a number.
- Storing a best value for each key in a list of fixed size.
