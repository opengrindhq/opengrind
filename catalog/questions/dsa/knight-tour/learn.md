## Pattern

Backtracking: extend one path, erase the last label at a dead end, and try the next jump. Then choose the order of the jumps so that dead ends are rare.

## Key insight

A square with few unused neighbours can't wait. Each time the knight passes it by, it loses a way in. So go first to the square with the fewest ways on, and keep the undo for the times this guess is wrong.

## Questions that lead there

1. Show `question`. Which squares can a knight in the middle jump to? What does each number on the second board mean?
2. If you had no idea which jump is good, how would you still find a tour? Show `dead-ends` and step through the first path.
3. The knight is stuck and the middle square is empty. Is there an earlier jump you could change? What do you do now?
4. What must happen to the labels of the failed path before the next one starts? Step on to the end.
5. When can you say for certain that no tour exists?
6. Show `hard-to-reach`, the first stage only. The knight can go to A or B. How many ways on does each have? Now show the count.
7. What happens to B if you take A first? Ask for a guess, then show the last stage.
8. So which square should you try first, every time? Show `fewest-first` and step through it.
9. How many labels did this run erase? Compare it with 50 for the fixed order.
10. Can we now drop the undo? Ask for a guess, then show `rule-alone`.

## Traps

- **Trusting the rule and dropping the undo.** Ask: "The knight is stuck. How do you know no other order works?" Let them run `six-by-four`.
- **Leaving labels behind after a dead end.** Ask: "Who used this square, this path or the one that failed?" Let them run `six-by-four`.
- **Swapping rows and columns.** Ask: "How many rows should the answer have?" Let them run `three-by-four`.
- **Checking for a full board only after a jump.** Ask: "How many jumps does a board with one square need?" The start alone is a full tour. Let them run `example-3`.

## Prerequisites

- Recursion, and a call that returns whether it succeeded.
- Checking that a row and a column are inside a grid.
