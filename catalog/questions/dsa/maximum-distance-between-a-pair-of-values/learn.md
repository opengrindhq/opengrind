## Pattern

Two pointers moving the same way, one in each array. Neither ever goes back.

## Key insight

`nums1` never goes up. So every value of `nums2` that was big enough for one `i` is big enough for the next, and `j` can carry on from where it stopped.

## Questions that lead there

1. Show `question`. Which pairs are allowed, and what are we making as large as we can?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for two arrays of 100,000 values?
4. Look at one row of the finished grid. Once a value of `nums2` is too small, can a later one in that row be big enough?
5. Now go down one row. The value of `nums1` is the same or smaller. What happens to the values of `nums2` that were big enough?
6. So where can the next row start checking? Show `walk`, then step through it.
7. When `j` stops, where is the farthest partner, and what is its distance?
8. In the row of 60, the distance comes out as -1. Why does that do no harm?
9. How many times can `j` move in the whole run?

## Traps

- **Stopping at the first partner.** It is the closest one. Ask whether a later one could also be valid. Let them run `closest-is-not-farthest`.
- **Taking j itself as the partner.** It is one too far. Let them run `one-each`, which gives 1 instead of 0.
- **Comparing with a strict "greater than".** Equal values make a valid pair. Let them run `all-equal-run`, which gives 0 instead of 3.
- **Starting j again from i in every row.** The answer is right, but the worst case is as slow as checking every pair. Ask how often the second pointer moves on `staircase`: billions of times.

## Prerequisites

- Arrays, and a loop inside a loop.
- What "non-increasing" means: each value is the same as the one before it, or smaller.
