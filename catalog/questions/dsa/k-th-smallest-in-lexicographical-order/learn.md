## Pattern

The order is a dictionary order over the numbers, so each number is followed by all the numbers that start with it. That makes the numbers look like a tree of prefixes, and the question is how to count a branch without visiting it.

## Key insight

For a prefix, the numbers that start with it come in blocks by digit length, and the count of each block is simple to find. A whole block can be skipped in one move, so the walk only has to go down one digit at a time, not through every number.

## Questions that lead there

1. Write 1 to 15 in dictionary order. What comes right after 1: 10 or 2?
2. What comes right after a number's own block? How big is the block of 1 when n is 15?
3. For a prefix, which numbers start with it, and how do they group by length?
4. Can a whole block be skipped at once, and when is that the right thing to do?
5. When the block is too big to skip, what is the next number in order?
6. How many moves does a walk need, and how many digits can a number have?

## Traps

- **Counting past n.** Ask: "Does the block of 1 contain 15 and 19 when n is 13?" Let them run `uncapped-trap`.
- **Sorting as numbers.** Ask whether 10 comes before 2 in dictionary order. Let them run `ten-second`.

## Prerequisites

- Decimal digits and multiplying by ten.
- Counting numbers in a range.
- Dictionary order, and how text compares letter by letter.
