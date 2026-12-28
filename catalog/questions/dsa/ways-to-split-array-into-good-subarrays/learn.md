## Pattern

Find the choices that don't affect each other, count each one, then multiply.

## Key insight

Two neighbouring `1`s need exactly one cut between them. That cut has as many places as the distance between the two `1`s. Moving it changes nothing for the other cuts, so the numbers of places multiply.

## Questions that lead there

1. Show `question`. Why does this list always need three pieces?
2. Where can the first piece end? Why can't it go further?
3. How would you count the ways with no cleverness at all? Show `every-way`, then step through it.
4. Compare the three branches. What is the same under each one?
5. How many cuts fall between two neighbouring `1`s? Could there be none, or two?
6. If the `1`s are at positions 0 and 3, on which boxes can the next piece start? How does that count follow from 0 and 3?
7. The first cut has 3 places and the second has 2. How do they combine? Show `walk`, then step through it.
8. What do you need to remember from one box to the next?
9. What do zeros before the first `1` add? And after the last? Show `ends`.
10. What goes wrong if you multiply by the zeros between two `1`s? Show `zeros-trap`.
11. What should come back when the list has no `1`?

## Traps

- **Multiplying by the zeros.** Ask: "How many places does the cut have when two 1s touch?" Let them run `adjacent-pair`.
- **Counting the zeros at the front.** Ask: "Can a piece hold only the zeros before the first 1?" Let them run `example-2`.
- **Returning 1 when there is no 1.** Ask what a list of zeros can be cut into. Let them run `no-ones`.
- **Forgetting the modulo.** Ask how many ways five 1s give when each is 1,000 places after the last. Let them run `five-ones-apart`.

## Prerequisites

- Reading a list once while remembering a position.
- Multiplying the numbers of ways of separate choices.
- Taking a result modulo a number after each multiplication.
