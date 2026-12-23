## Pattern

Divide and conquer around a pivot: one pass puts one value in its final place, then each side is sorted the same way.

## Key insight

After a pass, everything before the pivot is smaller and nothing after it is. So the pivot never moves again, and no value on one side needs comparing with one on the other.

## Questions that lead there

1. Show `question`. How would you sort it by picking the smallest value left, again and again? How many looks is that for 20,000 values?
2. Take only the last value, 5. What would you count to know which position it belongs in?
3. You look at every other value once. Which ones must end up before the 5? Show `one-pass`, then step through the first pass.
4. Pause at the first swap. Why is it safe to send the 9 further back?
5. Another 5 comes up. Which side does it go to, and why does it matter that it goes somewhere?
6. The pivot is placed. What do you know about each side? Does a value on the left ever need comparing with one on the right?
7. How short does a piece have to be before it needs no pass? Step to the end.
8. Show `every-pass`. How does the tinted part change from row to row? What does that say about the cost?
9. What if the list is already in order? Let them guess, then show `already-sorted` and step through it.
10. If both sides were sorted by recursion there, how deep would the calls go? Which side can a loop handle instead?

## Traps

- **Dropping values equal to the pivot.** Ask: "The pivot is 5 and there is another 5. Which list does it go into?" Let them run `duplicates-mixed`.
- **Sorting only one side.** Ask: "After the first pass, which values may still be out of order?" Let them run `negatives`.
- **Recursing into both sides.** The answer is right, but on input in order the calls go as deep as the list is long. Let them run `deep-sorted`.
- **Including the pivot in a side.** If the pivot is the largest value, that side never gets shorter. Ask what positions each side covers.

## Prerequisites

- Arrays, and swapping two values by position.
- Recursion, and why very deep calls can fail.
