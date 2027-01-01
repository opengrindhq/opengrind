## Pattern

Try every subset, written as the bits of a number (a bitmask). It fits because there are at most 15 cities, so fewer than 32,768 groups.

## Key insight

The roads form a tree, so each road inside a group joins two of its pieces. The group is connected exactly when its roads number one less than its cities. Its distances are then the same as on the full map, so they can be measured once.

## Questions that lead there

1. Show `question`. Are cities 1, 2 and 3 a connected group? Are cities 2 and 3 on their own?
2. Each city is in the group or out of it. How many groups is that for 3 cities, and for 15?
3. Take one group. How could a walk tell you whether it is connected? What else does the walk give you?
4. Show `walk-groups`, then step through it. Why is the group of cities 2 and 3 left out?
5. Which distances did you measure more than once?
6. Show `count-pieces` with no roads put in. How many pieces are there? Put in the roads one at a time. What does each road do to the number of pieces?
7. So how many pieces does any group have, and when is that one?
8. Could a connected group hold two cities but miss a city on the route between them? What does that say about their distance?
9. So what can you measure before trying any group?
10. Show `count-roads`, then step through it. What is the work for one group now?

## Traps

- **Measuring from one city only.** Ask: "Is your starting city always at an end of the group?" Let them run `trap-min-middle-four`.
- **Skipping the connected check.** Ask: "Cities 2 and 3 are 2 apart on the map. Do they make a group on their own?" Let them run `three-cities`.
- **Counting one-city groups.** Their spread is 0, and the list has no place for 0. Ask: "Where does your code put a group of one city?" Let them run `pair-reversed`.
- **Bits that don't line up with city numbers.** The last city uses the last bit, one place below its number. Ask: "Which bit is the last city, and does your loop ever set it?" Let them run `example-1`.

## Prerequisites

- A tree as a list of roads, and breadth-first search on it.
- Reading the bits of a number with a shift and an "and".
- A two-dimensional list as a table of distances.
