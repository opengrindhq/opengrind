## Pattern

Greedy cutting: walk the list once and end each piece at the first point where it can.

## Key insight

A piece that scores zero stays at zero whatever joins it. So ending it at the first zero costs nothing and leaves the most numbers for later pieces.

## Questions that lead there

1. Show `question`. What does a piece with one number score? What happens to the score when another number joins?
2. Can adding a number ever turn a bit on in the AND?
3. Put the whole list in one piece. Show `shared-bit`, then step through it. Which bit is left, and why does every piece have it?
4. So what does each extra piece cost when the AND of the whole list isn't zero? How many pieces is best?
5. Now say the AND of the whole list is zero. What must every piece of the best cut score?
6. Show `end-sooner` at its first stage. Does the first piece need its last number?
7. Show the next two stages. What did the spare number do for the piece after it?
8. So where should each piece end? Show `walk`, then step through it.
9. The list ends with a piece that isn't at zero. Where can its numbers go?

## Traps

- **Counting the unfinished tail.** Ask: "What does that last piece add to the total?" Let them run `tail-piece-trap`.
- **Returning zero pieces.** When no piece ever closes, the answer is one, not zero. Let them run `one-element`.
- **Testing before the new number joins.** A piece then closes one number late, and a zero at the very end is missed. Let them run `two-zeros`.
- **Starting a new piece from zero.** The AND of nothing must have every bit on. From zero, every number looks like a finished piece. Let them run `equal-nonzero`.

## Prerequisites

- Bitwise AND on two numbers, and reading a number as bits.
- Arrays and a single pass over them.
