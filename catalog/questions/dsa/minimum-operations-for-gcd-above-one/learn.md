## Pattern

Parity: replace each value by odd or even, then count what the operations must cost.

## Key insight

No operation can create a shared odd factor, so every value has to become even. Two odd neighbours cost one operation. An odd value left without an odd neighbour costs two.

## Questions that lead there

1. Show `question`. When is the answer 0, before any operation?
2. Suppose 3 divides both a − b and a + b. What does that say about a and b?
3. So which common divisor can an operation create? What must every value become?
4. Show `odd-and-even`. What does an operation do to two odd values? Step to the answer.
5. What does it do to an odd value beside an even one? How many operations until both are even?
6. Show `clear-values`, then step through it. Before each step, say which two values are replaced.
7. In that picture, why did the last value cost more than the others?
8. Did we ever need the new values, or only whether they were odd?
9. What does a block of four odd neighbours cost? A block of five?
10. Show `count-blocks`, then step through it. What does each block add when it ends?
11. Can one operation ever clear more than two odd values? What does a mixed pair do to the count of odd values?
12. What do 3, 9 and 27 already share? Show `factor-missed`, then step through it. What must the code do first?

## Traps

- **Skipping the gcd check.** Ask what 3, 9 and 27 already share. Let them run `shared-odd-factor-trap`.
- **Pairing odd values that aren't neighbours.** Ask what an operation does to an odd value and an even one. Let them run `isolated-odds`.
- **Charging extra for every block.** A block of even length pairs up exactly. Let them run `two-odd-adjacent`: one operation, not two.
- **Forgetting the block still open at the end.** Ask what closes a block when no even value follows it. Let them run `seven-ones`.

## Prerequisites

- The greatest common divisor, and how to find it for a whole list.
- Adding and subtracting odd and even numbers.
- A single pass that tracks the current stretch of a list.
