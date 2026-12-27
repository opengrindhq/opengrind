## Pattern

One pass over the list with a hash map that keeps the best item of each group so far.

## Key insight

A user competes only with the best user of the same department so far. One comparison settles it, and the loser can never be the answer.

## Questions that lead there

1. Show `question`. Which user wins ops, and which users did you have to look at?
2. If there were only one department, what would you remember as you read the list?
3. Now there are many. What does it cost to read the whole list once for each department?
4. Take cy, in ops. Which of the users already read could stop cy from winning?
5. So what must you remember for each department, and how would you find it quickly?
6. Show `one-pass`, then step through it. When a user is crossed out, why can that user never come back?
7. What happens at the first user of a department?
8. When cy takes over the ops entry, does ops move in the table? Why does that matter for the answer?
9. In the last step, fay ties cy. Who should stay, and which comparison does that?
10. Show `later-tie`, then step through it. What should its comparison be instead?

## Traps

- **Letting a tie replace the best.** Ask: "The two times are equal. Which user comes first in the lists?" Let them run `tie-trap`.
- **Returning the departments in the wrong order.** Sorting them, or removing and adding an entry again when its best changes, loses the order of first appearance. Ask: "Which department did you read first?" Let them run `example-1`.
- **Starting each best time at zero.** A user last seen at zero never beats it, so the department goes missing. Ask: "What if the only user has time zero?" Let them run `one-user`.
- **Comparing only with the user just before.** Users of one department can be spread over the list. Let them run `best-inside`.

## Prerequisites

- Finding the highest value in a list with one pass.
- Reading and writing a dictionary or map by key, and what a lookup costs.
