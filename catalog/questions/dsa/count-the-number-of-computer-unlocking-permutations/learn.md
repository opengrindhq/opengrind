## Pattern

Counting orders: show that the choices don't depend on each other, then multiply the number of choices.

## Key insight

If computer 0 is lower than every other computer, it can unlock any of them at any turn, so every order works. If even one computer is not above it, no order works.

## Questions that lead there

1. Show `question`. Which computers can be unlocked first, and whose password do they use?
2. How would you count the orders with no cleverness at all? Show `every-order`, then step through it.
3. In that tree, was any choice ever refused? Why not?
4. How many orders could there be for 14 computers?
5. Now suppose one computer is lower than computer 0. Show `blocked` at its start. Who could unlock it?
6. What if another computer in the shaded band unlocked it? Then who unlocked that one? Step through `blocked` to the end.
7. What if its complexity is the same as computer 0's?
8. Nobody is blocked and two computers are locked. How many orders are there? And with three? Show `count`, then step through it.
9. What is the product for `n` computers, and how do you keep it small?

## Traps

- **Letting a tie pass.** Ask: "Can 5 unlock 5?" Let them run `equal-to-root`.
- **Comparing each computer with its left neighbour.** On `falling-after-root` each column is lower than the one before it, yet every order works. Ask whose password computer 2 can use.
- **Checking only computer 1.** The blocked computer can come later. Let them run `repeat-after-root`.
- **Multiplying one time too many.** Computer 0 has no choice of place. Let them run `min-size-rising`: there is one order, not two.
- **Taking the modulo only at the end.** The product overflows in C++ and Java, and loses digits in JavaScript. Let them run `large-open`.

## Prerequisites

- Arrays and a single pass over them.
- Counting by multiplying choices.
- Modulo, and why it can be taken after each multiplication.
