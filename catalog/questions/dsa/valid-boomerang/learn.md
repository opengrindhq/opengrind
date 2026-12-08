## Pattern

A direct geometry check with one comparison, where the trick is to avoid division.

## Key insight

Three points lie on one line when two steps from the same base point point the same way. Compare the steps by multiplying across, which works even for a vertical line.

## Questions that lead there

1. What must be true of three points for them to be a straight line?
2. Pick one point as a base. What are the two steps from it?
3. When do two steps point the same way?
4. What goes wrong if you divide to get a slope?
5. What do two identical points do to your check?

## Traps

- **Distinct points are not enough.** Ask: "Can three different points still sit on one straight line?" Let them run `increasing-line`.
- **Dividing to get slopes.** With whole-number division, 1/3 and 2/5 both become 0. Ask: "Do these two slopes really match?" Let them run `close-slopes`.
- **Shared coordinates look like failure.** Ask: "Must every x be different for the points to be a boomerang?" Let them run `shared-axis`.

## Prerequisites

- Coordinates and simple arithmetic on them.
- Comparing two numbers without dividing.
