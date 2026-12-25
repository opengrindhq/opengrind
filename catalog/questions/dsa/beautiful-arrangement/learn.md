## Pattern

Dynamic programming over subsets: fill the positions in order, and keep one count for each set of used numbers.

## Key insight

Two orders that used the same numbers can be finished in exactly the same ways. The next position and the free numbers are the same, so one count can stand for them all.

## Questions that lead there

1. Show `question`. Why does the first one pass? Which positions break the second one?
2. How would you count them with no cleverness at all? Show `every-ordering`, then step through it.
3. How many orderings are there for 15 numbers?
4. Once 3 is at position 2, can anything placed later save that ordering? What should you do instead?
5. Show `search`, then step through it. Stop at the red box and ask why it has nothing under it.
6. Look at the two orange boxes. What is different about them? What is the same?
7. So what do you need to remember about the numbers already placed, and what can you forget?
8. If you know which numbers are used, how do you know which position is next?
9. How could one whole number say which numbers are used?
10. Show `used-sets`, then step through it. Before each step, ask which free numbers fit and which boxes gain ways.
11. Why is a box's count complete by the time we hand it on?

## Traps

- **Not testing the last position.** Only one number is left, but does it have to fit? Let them run `four`.
- **Testing one direction only.** Ask whether a position may hold a number smaller than itself. Let them run `two`.
- **Adding a number that is already used.** Ask what happens to a box when it hands its count to itself. Let them run `two`.

## Prerequisites

- Recursion that takes a choice back and tries the next one.
- Bits: setting one, testing one, and counting them.
- Dynamic programming: building a larger answer from smaller ones.
