## Pattern

Walk a list of changes once, keeping a running number and the best value seen so far.

## Key insight

Each altitude is the one before it plus one gain. You never need to add the gains from the start again. One running number is enough, and the highest value is kept as you go.

## Questions that lead there

1. If you knew the altitude at point 3, how would you find the altitude at point 4?
2. To find the altitude at the last point, how many gains do you add? Do that again for every point. How much work is it?
3. Does a walk always finish at its highest point? Try a walk that climbs and then comes back down.
4. Should the starting point be part of the answer? What is the highest point on a walk that only goes down?
5. Which two numbers do you need to carry forward as you read each gain?

## Traps

- **Ending at the end.** Ask: "Where is the hiker when the walk stops, and is that the highest point?" Let them run `peak-then-fall`.
- **Skipping the start.** Ask what the highest point is when every step goes down. Let them run `all-down`.
- **Taking the biggest step.** Ask whether one gain can ever be larger than the altitude after several gains. Let them run `steady-climb`.
- **Long trails.** Ask what happens to the answer when the peak is in the middle of a long walk. Let them run `rise-then-fall`.

## Prerequisites

- Arrays and a single pass over them.
- Adding a list of positive and negative numbers one at a time.
