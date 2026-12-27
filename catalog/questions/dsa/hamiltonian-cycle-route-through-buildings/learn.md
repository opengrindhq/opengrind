## Pattern

Backtracking over walks, with a memory of the states that failed. A state is the set of used buildings and the place where the truck stands.

## Key insight

Whether a walk can be finished depends only on which buildings are used and where the truck stands. The order of the visits so far makes no difference, so a state that failed once never needs a second search.

## Questions that lead there

1. Show `question`. What must be true of the last building on the route?
2. How would you find a route with no cleverness at all? Show `every-order`, then step through it.
3. Six of those orders start with 1. What work do they share?
4. How many orders are there for 11 buildings, and when must you try them all?
5. Suppose the truck drives one road at a time. What should it do when no road leads to a new building?
6. Show `same-state` up to the second walk. What do the two walks have in common?
7. Now show what is left. Can the second walk do anything the first one couldn't?
8. So what is worth writing down when a walk fails? Show `walk`, then step through it.
9. At the walk 0, 2, 1, 3, why is it safe to turn back without looking at a road?
10. Every building is visited. Are you done? Show `no-road-home`.
11. How many different states can there be with 12 points?

## Traps

- **Forgetting the road home.** Ask: "Every building is visited. Can the truck get back to the head?" Let them run `line-of-buildings`.
- **Remembering only the building that failed.** Ask: "Building 1 failed when it came first. Must it fail when it comes after 2 and 3?" Let them run `example-4`.
- **Not undoing the last step.** Ask: "The walk failed at 3. Is 3 still in your route when you try the next road?" Let them run `head-with-two-doors`.
- **Never turning back.** Ask: "You took the first road and got stuck. Does that prove there is no route?" Let them run `example-4`.
- **Refusing a single building.** With one building, the truck drives out and back on the same road, and that is a valid route. Let them run `two-buildings-linked`.

## Prerequisites

- A recursive function that tries each choice and undoes it.
- Reading a grid of zeros and ones as roads between points.
- A set, and what a lookup in it costs. Using the bits of an integer as a small set helps.
