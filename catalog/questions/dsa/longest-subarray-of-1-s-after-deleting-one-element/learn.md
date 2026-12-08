## Pattern

A stretch of an array that must satisfy one simple rule, grown and shrunk as you move across it.

## Key insight

Removing one element joins the 1s on either side of it. So the best run after the removal is a stretch of the original array that holds at most one zero. Measure the longest such stretch, then take one off, because something must go.

## Questions that lead there

1. After you remove one element, where does the longest run of 1s come from in the original array?
2. How many zeros can that stretch hold, and why not more?
3. If you move from left to right, what happens to the stretch when a second zero appears?
4. Which edge of the stretch should move, and how far?
5. When the stretch has no zero at all, what does the removal take away?
6. So what do you return from the longest stretch?

## Traps

- **Forgetting the removal when there is no zero.** Ask: "If all the elements are 1s, what does the removal take away?" Let them run `all-ones-four`.
- **Allowing two zeros.** Ask: "How many zeros can you remove?" Let them run `two-zeros-apart`.
- **A single 1.** The only element must go, so the answer is 0. Let them run `single-one`.

## Prerequisites

- Scanning an array with an index that moves right.
- Keeping a count of items inside a moving stretch.
