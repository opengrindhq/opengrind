## Pattern

Greedy: take the best item left at each step, then notice the order never changes and count instead of looping.

## Key insight

Each pick uses one of the `k` places whatever its number is. So take the 1s first, then the 0s, and only then the -1s. The sum is the 1s taken minus the -1s forced.

## Questions that lead there

1. Show `question`. How many items must we pick, and can we stop early?
2. Which item would you pick first, and why?
3. The 1s have run out. What would you pick next, and what does it do to the sum?
4. When are you forced to pick a -1? Show `one-at-a-time`, then step through it.
5. At the end, could swapping a picked item for one left in the bag raise the sum?
6. Does the order of the picks ever change from one bag to another?
7. So how many 1s are taken, without looping? What if the bag has more 1s than `k`?
8. How many picks do the 1s and 0s cover, and what is left for the -1s? Show `take-in-order`, then step through it.
9. What should that last count be when the 1s and 0s cover every pick?

## Traps

- **Leaving the 0s out of the count.** The -1s then start as soon as the 1s run out. Ask: "What else could fill that place?" Let them run `zeros-absorb`.
- **A negative count of -1s.** Without `max(0, ...)`, subtracting a negative count raises the sum. Let them run `zeros-absorb` and ask how one 1 can make 2.
- **Taking every 1 in the bag.** When k is smaller than the number of 1s, only k can be taken. Let them run `example-3`.
- **Stopping when the sum starts to fall.** Exactly k items must be picked. Let them run `example-1`.

## Prerequisites

- The smaller and larger of two numbers, `min` and `max`.
- A loop that keeps a running sum.
