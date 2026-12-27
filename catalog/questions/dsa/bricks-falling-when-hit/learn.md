## Pattern

Union-find on time run backwards. When removals split groups, take everything out first, then put things back and join groups.

## Key insight

Put the hit bricks back, last hit first. The bricks that join the roof's group when a brick comes back are the ones that fell when it was hit.

## Questions that lead there

1. Show `question`. The first hit takes out one brick. Why does the brick below it fall, and why do the others stay?
2. With no cleverness, how would you find what falls after a hit? Show `search-again`, then step through it.
3. In that picture, why do the last two hits drop nothing?
4. What goes wrong if fallen bricks stay on the wall? Show `left-behind`, then step through it.
5. How many cells does the search read for 40,000 hits on a grid of 40,000 cells?
6. Taking a brick out can split a group. What can putting a brick back do to groups? Which one is easier to keep track of?
7. You know every hit before you start. How could you use that?
8. How would you tell quickly that a group reaches the top row? What if the whole top row were joined to one extra point?
9. Show `put-back`, up to the start. Which bricks are on the wall, and why is the roof group's size 1?
10. Step through `put-back`. When the roof group grows from 2 to 6, how many bricks fell at that hit, and why isn't it four?
11. One brick comes back and the roof group doesn't grow. What had happened to that brick before its hit came?

## Traps

- **Leaving fallen bricks on the grid.** In the version that searches after each hit, ask what a later hit sees where a brick fell. Let them run `fallen-is-gone`.
- **Subtracting one when the roof group didn't grow.** Ask what growth minus one gives when the brick comes back loose. The answer turns into -1. Let them run `fallen-is-gone`.
- **Putting back a brick that was never there.** Ask what a hit on an empty cell should do on the way back. The false brick links real ones. Let them run `mixed-hits`.
- **Never joining the top row to the roof.** Then nothing joins the roof group, and every count is 0. Let them run `column-drop`.
- **Joining to the roof only while setting up.** A brick in the top row may be a hit brick too, so it needs the same join when it comes back. Let them run `reconnect-around`.
- **Searching the wall after every hit.** Ask how long that takes on the largest grid. Let them run `full-field`.

## Prerequisites

- Grid neighbours, and bounds checks at the edges.
- Searching a grid outward from several cells at once.
- Union-find: roots, joining two groups, and keeping a size at each root.
