## Pattern

Carrying a small set of results from one end position to the next. It works for OR because a longer part never loses a bit.

## Key insight

Making a part longer never turns a bit off. So the parts that end at one position have at most 30 different ORs for numbers up to a billion. The next position's ORs come from those values, plus the new number alone.

## Questions that lead there

1. Show `question`. What is the OR of the first two numbers? How far is it from k?
2. How would you find the smallest distance with no cleverness at all? Show `every-part`, then step through it.
3. How many parts does a list of 100,000 numbers have?
4. Look at the last column of the OR grid. Do you see a value twice?
5. Take only the parts that end at the last number. Show `last-column` up to the parts. As a part gets longer, can a bit go from 1 back to 0?
6. So how many different ORs can the parts ending at one position have? Now show the bits that turn on.
7. A new number arrives. Which parts end at it? How does each one relate to a part that ended just before?
8. Two of those parts have the same OR. Do we need to remember both?
9. What do you keep from one number to the next, and what do you measure each time? Show `carry-values`, then step through it.

## Traps

- **Stopping before measuring the first OR above k.** Ask: "Could a value just over k be nearer than everything under it?" Let them run `trap-over-k`.
- **Forgetting the new number alone.** Ask: "Which part ends at the very first number?" Let them run `lone-value`.
- **Only the parts that start at the first number.** Ask: "Which starting points does your loop ever use?" Let them run `best-inside`.
- **Returning the best of the last position only.** Ask: "Where did the parts that ended earlier go?" Let them run `example-4`.
- **Keeping one value for every part, repeats included.** The answer is still right, but the work is quadratic again. Let them run `huge-all-equal`.

## Prerequisites

- Bitwise OR, and reading a small number in binary.
- Absolute difference as a distance.
- Nested loops over the starts and ends of parts.
