## Pattern

Count the paths between states that all look alike. Give alike states one shared count, then use the total and the difference to skip the steps.

## Key insight

A move goes from any rotation to any other, never to itself. So all rotations except the start have the same count. The start is always one ahead or one behind, and all the counts add up to `(n - 1)^k`. That total and that difference give both counts at once.

## Questions that lead there

1. Show `question`. What strings can you get from `pqrst` in one move? How many are there?
2. After two moves, can you reach a string that one move can't?
3. Show `one-move`, first stage. What does the number of a rotation mean?
4. Which rotations are one move away from rotation 0? And from rotation 1? Take the next two stages.
5. Now read down one column. Where can the last move have come from? Show the last stage.
6. `abab` has two rotations that read `abab`. How would you find all the rotations that read `t`? Show `places`, then step through it.
7. How many different counts do you need after each move? Show `count-moves`, then step through it.
8. How long does that take when `k` is 10¹⁵?
9. Compare the start with any other rotation in each row. What do you notice? Show `lead`, and ask for the reason before each step.
10. How many sequences of `k` moves are there in all?
11. You know the total, and you know the start is one behind. How do you get each count? Show `equal-shares`, then step through it.
12. How do you work out a huge power quickly? And how do you divide when you only have a remainder?

## Traps

- **Counting the start like the others.** Ask: "In abab after two moves, how many ways lead back to the start, and how many to rotation 2?" Let them run `same-start-trap`.
- **Finishing on one rotation only.** A string that repeats reads t in several places. Let them run `period-three-once`.
- **Letting a move stay put.** Moving no letters is not a move, so there is one choice fewer than there are letters. Let them run `example-3`.
- **Replacing one count too early.** The new count of the others needs the old count of the start. Let them run `two-letters-return`.
- **Dividing a remainder by n.** Ask whether a remainder must divide evenly when the full number does. Let them run `random-twelve`.
- **Walking through every move.** It is right, but a huge k never finishes. Let them run `big-k-same`.

## Prerequisites

- Rotations of a string, and searching for one string inside another.
- Updating two counts together, one step at a time.
- Fast exponentiation, and dividing under a prime modulus.
