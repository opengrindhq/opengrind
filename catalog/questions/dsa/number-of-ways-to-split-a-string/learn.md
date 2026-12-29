## Pattern

Fix what is forced, then multiply the choices left in each separate gap.

## Key insight

The three pieces share the ones equally and in order, so which ones each piece holds is already decided. A cut only chooses which zeros go on each side of it. Its places run from the last one of a piece up to the first one of the next. The two cuts don't affect each other, so their numbers of places multiply.

## Questions that lead there

1. Show `question`. How many ones must each piece hold here?
2. How would you count the ways with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs of cuts is that for 100,000 characters?
4. Look at the green cells. What shape are they, and what does that say about the two cuts?
5. Show `slide` up to the string. With six ones, which ones must be in the first piece? Which are in the middle one?
6. Now show the places for each cut. If a gap holds one zero, how many places does the cut have? And with two zeros?
7. When the first cut slides, does the second cut gain or lose any place? So how do the two numbers combine? Show every split.
8. If you know the position of every one, how do you find the places in a gap without walking over it? Show `measure`, then step through it.
9. What if the number of ones doesn't divide by three?
10. What if there are no ones? Show `no-ones`. Why is it a triangle and not a square, and how many cells does it have?

## Traps

- **Returning 0 when there are no ones.** Ask: "How many ones does each piece of a string of zeros hold?" Let them run `three-zeros`.
- **Multiplying the zeros, not the places.** Ask: "Two ones stand side by side. Can a cut go between them?" Let them run `three-ones`.
- **Forgetting that the number of ones must divide by three.** Ask what each piece would hold with eight ones. Let them run `eight-ones`.
- **Leaving out the modulo.** Ask how large the product can get when both gaps are long. Let them run `big-product`.
- **Multiplying in 32 bits.** Ask what 99,999 times 99,998 is, for a long string of zeros. Let them run `all-zeros-long`.

## Prerequisites

- Reading a string once and keeping a list of positions.
- Multiplying the numbers of ways of separate choices.
- Counting the ways to choose two things out of many.
- Taking a result modulo a number.
