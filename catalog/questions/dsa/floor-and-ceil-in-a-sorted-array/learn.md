## Pattern

Binary search for the place where a sorted array changes, not for a value. One yes-or-no question splits the array into two sides, and both answers sit where the sides meet.

## Key insight

Ask "is this value below `x`?" along the sorted array. The answers go from yes to no once. The first no is the ceiling. The floor is the value just before it, or `x` itself when the ceiling is `x`.

## Questions that lead there

1. Show `question`. Which value is the floor of 12, and which is the ceiling?
2. How would you find both with no cleverness at all? Show `scan`, then step through it. Why does the floor keep changing while the ceiling is set only once?
3. How many reads does that take for 100,000 values?
4. Show `boundary` with the array only. Say "below" or "at least" for each value. How many times does your answer change?
5. Show the two colours, then the two boxes. Where do the floor and the ceiling sit?
6. If I tell you one value is blue, what else do you know? And if it is orange?
7. So which value should we read first? Show `halve`, then step through it. Why does hi stop on a blue middle, while lo moves past an orange one?
8. What changes when `x` is already in the array? Show `exact`, then step through it.
9. What if no value is orange? What if no value is blue? Where does lo end each time?
10. Would "the first value greater than x" do as the ceiling? Show `strict`, then step through it. Which value does it skip?

## Traps

- **A ceiling greater than x.** Ask what the ceiling of a value that is in the array should be. Let them run `exact-middle`.
- **Forgetting that x may be in the array.** Every value equals x. Is there a value before the first blue? Let them run `all-equal-exact`.
- **Never reading the last value as the ceiling.** Ask whether the last value can be the ceiling. Let them run `value-limits-top`.
- **Starting hi on the last value.** Ask where lo should end when every value is below x. Let them run `above-all`.
- **Reading before position 0.** Ask what comes before the first value. Let them run `below-all`.

## Prerequisites

- Sorted arrays, and what the order promises.
- Integer division, for the middle position.
- A loop that ends when two positions meet.
