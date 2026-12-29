## Pattern

Find the largest the answer can be first. Here it is so small that a search turns into one yes-or-no check.

## Key insight

Two moves are always enough. The rook has two routes to the queen, and the bishop can't stand on both. If the bishop blocks a rook already in line, it steps off. So check whether one move is enough: is some line to the queen clear?

## Questions that lead there

1. Show `question`. Which squares can the rook reach in one move? Which can the bishop? What would stop either of them?
2. How would you solve it with no cleverness, by trying moves? How many boards can one move lead to?
3. Show `two-routes` at its start. How can the rook reach the queen in two moves? Step through the two routes.
4. Where would you put the bishop to stop the rook? Can it stop both routes? Step to the end.
5. What if the rook is already in the queen's row, with the bishop between them? Show `step-aside`, then step through it.
6. So what are the only possible answers? What is left to check?
7. Which lines could a white piece capture along? Show `clear-line`, then step through it.
8. How do you tell from the row and column numbers that the bishop and the queen are on one diagonal?
9. The bishop lines up with the queen. Is that enough? Show `line-blocked`, then step to the diagonal.
10. How would you check in code that the rook is on that diagonal, and between the other two?

## Traps

- **Forgetting that the bishop can block the rook.** Ask: "What is between the rook and the queen?" Let them run `rook-blocked-by-bishop`.
- **Checking blockers for the rook only.** Ask: "Can the rook get in the bishop's way?" Let them run `bishop-blocked-by-rook`.
- **Treating any bishop on the rook's line as a blocker.** Ask: "Which side of the rook is the bishop on?" Let them run `bishop-behind-rook`.
- **Treating any rook on the bishop's diagonal as a blocker.** Ask: "Does the bishop pass the rook before it reaches the queen?" Let them run `rook-behind-bishop`.

## Prerequisites

- How a rook and a bishop move.
- Comparing positions by row and column, and absolute difference.
