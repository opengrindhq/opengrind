## Pattern

Counting with number theory: find which numbers have the property, then count them without testing each one.

## Key insight

The rounds that flip a bulb come in pairs that multiply to its number, and a pair cancels out. One flip is left over only when a round is its own partner. That happens exactly when the bulb's number is a perfect square.

## Questions that lead there

1. Show `question`. Which rounds flip bulb 6? What do those numbers have in common?
2. A bulb starts off. What must be true of its number of flips for it to end on?
3. How would you find the answer with no shortcut? Show `flip-counts`, then step through it. Which bulbs end on?
4. How much work is that for a billion bulbs?
5. Round 2 flips bulb 6. Which other round must flip it too, and why?
6. Show `pairs`, then step through it to bulb 4. Why does round 2 add only one flip there?
7. So which bulbs can have an odd number of flips?
8. How many such bulbs are there from 1 to `n`? How can you get that number without a loop?
9. What should happen when `n` itself is one of them? Show `one-short`, then step through it.

## Traps

- **Rounding the root to the nearest whole number.** Ask which squares fit when there are 8 bulbs and the root is about 2.83. Let them run `just-short`.
- **Leaving out the last bulb.** Ask what happens to it when its number is a square. Let them run `perfect-edge`.
- **Testing every bulb.** It gives the right answer on small rows, but it is too slow at a billion. Let them run `value-limit`.

## Prerequisites

- Divisors, and the remainder operator.
- Square roots, and rounding down.
