## Pattern

The fewest moves between two states when every move costs the same: breadth-first search. The points are the codes, and the links are never stored, since a code's eight neighbours can be made by turning its dials.

## Key insight

Every turn costs one, so a new code never needs fewer turns than a code already waiting. A plain queue stays in order by itself, and the first time a code is reached is by a shortest route.

## Questions that lead there

1. Show `question`. If there were no dead ends, how many turns would the target take? What can a dead end change?
2. What codes can the lock show after one turn? Show `one-turn`, then step through it.
3. What does turning a 0 down show, and how many turns is that?
4. If you follow one route and it reaches the target, how do you know another isn't shorter?
5. Suppose you know the turns to every waiting code. Which one can you be sure about? Show `cheapest`, then step through it.
6. In `cheapest`, how many turns does a new code need, compared with the code just taken?
7. Could a code already waiting need more turns than the new one? So where in the line does the new code belong? Show `outward`, then step through it.
8. In `outward`, `0011` can turn to `0021` after `0020` has reached it. Why is it safe to leave `0021` alone?
9. How would the search show that the target can't be reached?

## Traps

- **Forgetting the dead start.** Ask what the lock can do if the start code is on the list. Let them run `start-blocked`.
- **Forgetting the wrap.** Ask how far 9 is from 0. Let them run `wrap-to-nine`.
- **Adding up the dials.** Ask whether a dead end could sit on every route of that length. Let them run `walled-last-wheel`.
- **Taking the first route found.** Ask whether the first route to the target is the shortest. Let them run `two-ways-round`.
- **A walled-in target.** Ask what happens when every neighbour of the target is a dead end. Let them run `walled-target`.

## Prerequisites

- Graphs as points and links.
- A queue: join at the back, leave from the front.
- Sets and maps for looking up a code quickly.
