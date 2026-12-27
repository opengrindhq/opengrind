## Pattern

One pass that filters first, then keeps the closest item, with a distance measured on a sphere.

## Key insight

A gap in degrees is not a distance, because a degree of longitude gets shorter toward the poles. Measure each usable region with the Haversine formula, and one pass finds the closest.

## Questions that lead there

1. Show `question`. Which regions can't be the answer, wherever the point is?
2. What must the registry remember about each region, and how would you find one by its name?
3. How would you tell which of two regions is closer? If they say "compare the degrees", show `flat-paper` and step through it.
4. Gdansk won with the smaller sum. Why might that be wrong? Show `degree-length`, one stage at a time.
5. At latitude 60, how far north would you have to go to match 9 degrees east?
6. So which part of the sum needs shrinking, and which doesn't? Show `two-parts`, then step through it.
7. You have measured one region. What do you need to remember before you look at the next?
8. What should happen when two regions are exactly as far? Show `one-pass`, then step through it.
9. Could the pass end with nothing remembered? What do you return then?

## Traps

- **Comparing degrees.** Ask how long one degree of longitude is near a pole. Let them run `example-4`.
- **Keeping the first region on a tie.** Ask which name the statement wants. Let them run `same-spot-three`.
- **Forgetting the capacity.** Ask what a region with capacity 0 can do for a user. Let them run `skip-zero-capacity`.
- **Letting a second add replace the first.** Ask what the statement says about a name that is already registered. Let them run `overwrite-with-zero`.
- **Giving degrees to sin and cos.** They take radians. Let them run `example-4`.

## Prerequisites

- Hash maps: storing and finding a record by its name.
- Finding the smallest item in one pass.
- Sine and cosine, enough to use a given formula.
