## Pattern

Interval dynamic programming. Solve every stretch of neighbouring operands, shortest first. Build each longer stretch from two shorter ones and a last operator.

## Key insight

Every grouping has exactly one last operator, and it splits the operands into two sides. If we know how many groupings of each side are true and how many are false, we can count the whole. OR and XOR can be true with a false side, so the false counts matter too.

## Questions that lead there

1. Show `question`. How many groupings does this expression have? Which of them are true?
2. We don't know which operator goes first. What do we know about the last one? Show `last-one`.
3. The left side has 2 groupings and the right side has 3. How many groupings is that together?
4. How would you count with no cleverness at all? Show `every-split`, then step through it.
5. At the last step, which stretches were asked for more than once?
6. How many different stretches can `n` operands have?
7. Is it enough to know how many groupings of each side are true? Show `true-pairs`, and ask for each operator before its grid appears.
8. If you had both counts for every shorter stretch, how would you count a longer one?
9. Which stretches can you count first? Show `stretches`, then step through it. Before each step, ask which two cells will be read.
10. How many tries is that for 100 operands?

## Traps

- **Counting XOR like OR.** Ask: "Both sides are true. What does XOR give?" Let them run `xor-four-true`.
- **Keeping only the true counts.** Ask: "Can an OR be true when its left side is false?" Let them run `false-then-true-end`.
- **Evaluating in the written order.** That looks at one grouping only. Ask: "What if the last two operands are grouped first?" Let them run `left-to-right-trap`.
- **Reading the wrong character as the operator.** Ask: "Where in the string is the operator after operand k?" Let them run `two-true-and`.
- **Filling the table row by row from the top.** Ask what the top right cell reads. The cells below it must be finished first. Let them run `example-4`.
- **Leaving out the modulo.** Ask how fast the counts grow. Let them run `big-or`.

## Prerequisites

- What AND, OR and XOR give for each pair of inputs.
- Recursion that tries every choice.
- Filling a table from small cases to large ones.
