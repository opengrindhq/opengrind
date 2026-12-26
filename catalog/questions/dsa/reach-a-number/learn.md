## Pattern

Work out which totals are possible, not which directions to take. Then walk up the number of moves until the target is one of them.

## Key insight

Turning around a move of length L lowers the final position by 2 × L. So k moves can land on the target exactly when their total reaches it and the gap between the two is even.

## Questions that lead there

1. Show `question`. Which part of a move is yours to choose, and which part is fixed?
2. How would you find the answer with no cleverness at all? Show `every-pattern`, then step through it.
3. How many patterns do 30 moves have?
4. Look at the row for two moves. How far apart are the places it lands?
5. Take three moves, all to the right. Where do you end? Show the first number line of `one-flip`.
6. Now turn move 2 around. How far does the end move, and why isn't it 2? Show the second number line.
7. So which gaps can flips close? What if the total is short of the target?
8. What would you check after each new move? Show `walk-up`, then step through it.
9. If the gap is even, how do you know some set of moves adds up to half of it?
10. What changes for a negative target?

## Traps

- **Stopping at the first total that reaches the target.** Ask: "How far past it are you, and can flips take back exactly that?" Let them run `trap-twelve`.
- **Using a negative target as it is.** The total is past it before the first move. Let them run `trap-minus-twelve`.
- **Adding only one more move when the gap is odd.** An even-length move leaves the gap odd. Let them run `trap-twelve`.
- **Taking back L for a flip, not twice L.** Go back to the second number line and ask where the other half goes.

## Prerequisites

- A loop with a running total.
- Odd and even numbers, and what adding an even number does to each.
