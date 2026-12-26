## Pattern

A cycle that uses the same amount every time round. Remove the full rounds in one step, then walk what is left once.

## Key insight

Every full trip round the class uses the same chalk and ends back at student 0. So only what is left after the full trips decides who runs short, and that is `k % trip`.

## Questions that lead there

1. Show `question`. Who takes the first piece, and who goes after the last student?
2. How would you find the student by just following the rule? Show `every-turn`, then step through the first trip.
3. How many pieces did that trip use? Will the next trip use more, fewer, or the same?
4. Finish stepping through `every-turn`. In which row did a student run short? Could it have happened in a full row?
5. With almost a billion pieces and five students who use one each, how many turns is that?
6. Show `full-trips` up to the pieces. What is different about the class after a full row, compared with the start? Now show the full trips crossed out.
7. How can you work out what is left without counting the trips one by one?
8. Could that amount be enough for a whole trip? What does that say about the last walk?
9. Show `one-scan`, then step through it. How many turns did it take, against `every-turn`?
10. What should happen to a student who needs exactly what is left? Let them answer, then step through `exact-fit`.

## Traps

- **Taking away only one trip.** Ask: "What if there is still enough for the whole class after that?" Let them run `wraps-many-times`.
- **Stopping at a student who has exactly enough.** Ask: "They need three and there are three. Can they take their turn?" Let them run `exact-fit-trap`.
- **Adding up one trip in a 32-bit integer.** This happens in C++ and Java. Ask how much chalk one trip can use with the largest class. Let them run `wide-trip`.

## Prerequisites

- A single pass over a list, keeping an amount that goes down.
- The remainder after a division, written `%` in code.
