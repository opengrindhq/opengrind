## Pattern

Split the work by kind of garbage. Each kind costs its bags plus the road its truck drives to reach its last stop, and the road comes from a running total.

## Key insight

Every truck starts at house 0 and collects everything of its kind as it passes. So a truck only has to reach the last house that holds its kind. The distance from house 0 to any house is the sum of the roads before it, so one running total of the roads gives every answer.

## Questions that lead there

1. Think about metal alone. Which house is the last one that holds metal?
2. How far does the metal truck drive to get there? Where does it start?
3. Does the paper truck need to drive past its own last house?
4. How many bags are there in total, and does each truck's collecting depend on the others?
5. If you walk the street once, how can you get the distance from house 0 to any house without adding the roads again each time?
6. What happens to a kind that never appears at all?

## Traps

- **Driving every truck to the end of the street.** A truck only has to reach its last house. Let them run `trap-early-last-stop`.
- **Starting the road count at the first stop.** The truck must drive from house 0 before it reaches its first stop. Let them run `trap-gap-before-first-stop`.

## Prerequisites

- Running totals over a list, sometimes called prefix sums.
- Tracking the last position where something happens while scanning once.
