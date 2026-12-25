## Pattern

A greedy walk over a sorted list, keeping only how far the sums reach without a gap.

## Key insight

If every sum below `missing` can be made, a number `x` no bigger than `missing` moves the gap to `missing + x`. A bigger number leaves the gap open. So use the next list number when it is small enough, and otherwise add `missing` itself, which moves the gap furthest.

## Questions that lead there

1. Show `question`. Which numbers from 1 to 12 can this list already make?
2. When we put one more number in, which new sums appear?
3. How would you find a number worth adding, with no cleverness at all? Show `every-sum`, then step through it.
4. How big does that set get when `n` is two billion?
5. What do we know about every sum below the first gap? So what is the least we need to remember?
6. Say sums 1 to 3 can be made. What does adding a 2 do? A 4? A 5? Show `one-more`, one row at a time.
7. So when does the next list number help, and what do we do when it doesn't?
8. Show `first-gap`, then step through it. Before each step, ask whether the next list number fills the gap.
9. Why must we add something when the next list number is bigger than the gap?
10. What happens to the gap each time we add it? How many added numbers can there be for `n` near two billion?

## Traps

- **Refusing a number equal to the gap.** Ask: "The list has exactly the value you are missing. Must you still add it?" Let them run `powers-of-two`.
- **Ignoring the list.** Ask: "Which numbers in the list help before you add anything?" Let them run `gap-after-one`.
- **A gap that outgrows 32 bits.** In C++ or Java, ask: "How large can the gap get when it doubles near the limit?" Let them run `top-end`.

## Prerequisites

- Sums of some of the numbers in a list, each used at most once.
- The largest value a 32-bit integer holds.
