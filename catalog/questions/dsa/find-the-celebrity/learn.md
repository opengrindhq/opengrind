## Pattern

Elimination: ask one question that always rules somebody out, then check the one who is left.

## Key insight

If person `a` knows person `b`, then `a` is not the celebrity. If `a` doesn't know `b`, then `b` is not. So one pass with a single candidate rules out everyone but one, and that one still needs a full check.

## Questions that lead there

1. Show `question`. What must a celebrity's row look like? And their column?
2. How would you find the celebrity with no cleverness at all? Show `test-each`, then step through it.
3. Which cells were read for person 0, and which for person 1? What was wasted?
4. Suppose person `a` knows person `b`. Which of the two can't be the celebrity, and why?
5. Suppose `a` doesn't know `b`. Which of the two is out now?
6. So how many people does one question rule out? How many questions until one person is left?
7. Which person should you carry on with after each answer? Show `one-out`, then step through it.
8. What do we know about the last person, and what have we not read yet? Show `check`, then step through it.
9. What if that person fails the check? Show `check-fails`. Why don't we need to go back and try anyone else?

## Traps

- **Stopping after the pass.** Ask: "If two people know each other, who is left, and are they a celebrity?" Let them run `edge-two-everyone-knows`.
- **Switching in the wrong case.** Ask: "The candidate doesn't know this person. Which of the two is out?" Let them run `edge-reversed-rule`.
- **Checking only the row or only the column.** Ask what happens when nobody knows anybody, and when everyone knows everyone. `edge-two-nobody` catches a check of the row alone, and `edge-two-everyone-knows` a check of the column alone.
- **Counting the diagonal.** Everyone knows themselves, so the candidate's own cell must be skipped.

## Prerequisites

- Reading a square matrix by row and by column.
- A single pass that carries one value along.
