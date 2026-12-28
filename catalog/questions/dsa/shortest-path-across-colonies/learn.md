## Pattern

Breadth-first search on a graph where every move costs 1, with groups of houses that are all one move apart.

## Key insight

The first house taken in a colony, at `d` seconds, gives every other house there `d + 1` or less. A later house of that colony can't do better by teleport, so each colony is opened once.

## Questions that lead there

1. Show `question`. From the blue house, which houses can you reach in 1 second?
2. What is the fastest way to the green house? Did it go through the colonies in order?
3. Every move costs the same. So which houses should you look at first, and which after those?
4. The first time you reach a house that way, could a later route to it be faster?
5. What goes on one house's list of moves? Show `relist`, then step through it. What do houses 1 and 2 of colony 0 find?
6. With 1,000 colonies of 100 houses, how many teleports are listed in all?
7. One house of a colony was taken at `d` seconds. What is the latest time any other house there can have?
8. Now take a second house of that colony. Could a teleport from it help anyone?
9. So what can it skip, and what must it still try? Show `open-once`, then step through it.
10. Why is the answer settled when the target is taken from the queue?

## Traps

- **Stepping over a boundary in one direction only.** Ask whether the walk can go back to an earlier colony. Let them run `back-step-trap`.
- **Skipping a later house completely once its colony is open.** Ask which moves belong to that house alone. Let them run `example-1`.
- **Walking a secret path both ways.** Ask what the statement says about its direction. Let them run `one-way-path-trap`.
- **Treating a teleport as free.** Every move takes 1 second, inside a colony too. Let them run `one-colony-jump`.
- **Counting boundaries instead of searching.** A secret path can beat the walk through the colonies. Let them run `one-jump-shortcut`.

## Prerequisites

- A queue, where the first in is the first out.
- Breadth-first search, and why it finds the fewest moves.
- Turning a pair such as (colony, house) into one number.
