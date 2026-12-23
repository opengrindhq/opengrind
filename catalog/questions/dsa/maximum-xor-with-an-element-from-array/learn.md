## Pattern

Answer the queries in an order that suits you, so the set of allowed numbers only grows. Search that set bit by bit with a binary trie.

## Key insight

One bit of the XOR is worth more than all the bits below it, so take the opposite of x's bit whenever some allowed number has it. Taken from the smallest limit up, the queries let one trie serve them all: numbers go in and never come out.

## Questions that lead there

1. Show `question`. For the query with x 6 and limit 20, is the largest number the best partner?
2. How would you answer one query with no cleverness at all? Show `every-check`, then step through it.
3. How many checks is that for 100,000 numbers and 100,000 queries?
4. Forget the limits. Which bit of the XOR would you settle first, and why is it safe to ignore the lower ones?
5. What bit do you want in the partner, given x's bit there? What if no number left has it?
6. How could you store the numbers so that you can ask that at each bit without reading them all? Show `walk`, then step through it.
7. In `walk`, why can a crossed-out branch never win? What did the orange bit cost?
8. Bring the limits back. What goes wrong if a number above the limit is in the tree?
9. Which numbers does limit 20 allow that limit 8 didn't? Does it lose any? So in which order would you take the queries?
10. Show `sweep`, then step through it. How do the answers get back into the order asked?

## Traps

- **Leaving out a number equal to the limit.** Ask what "at most" says about it. Let them run `equal-limit`.
- **Starting the best at 0.** Ask what a query should return when no number is allowed. Let them run `limit-below-all`.
- **Answering in input order.** A small limit that comes after a large one then sees numbers it may not use. Let them run `unsorted-mixed`.
- **Too few bits.** Ask how many bits one billion needs. Let them run `value-limit-pair`.

## Prerequisites

- XOR, one bit at a time, and reading a number in binary.
- Sorting positions by a value, so answers can go back in input order.
- A tree where each node has up to two children.
