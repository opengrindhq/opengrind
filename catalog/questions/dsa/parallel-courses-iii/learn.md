## Pattern

Longest path in a graph where each step has a cost. Work out the costs in an order where every course comes after its prerequisites.

## Key insight

A course can start only when its last prerequisite finishes, so its finish month is its time plus the latest finish among its prerequisites. If every course is handled after all its prerequisites, each finish month is final by the time it's used.

## Questions that lead there

1. For one course, what decides when it can start?
2. If you know the finish month of every prerequisite, how do you get the course's own finish?
3. Which courses can you handle right now, with nothing left to wait for?
4. When a course finishes, which other courses does that change, and how do you keep track of when they are ready?
5. Why does a course need all of its prerequisites finished before you work it out?

## Traps

- **Looking only one step back.** A course waits for its prerequisites' waits too. Let them run `two-hop`.
- **One pass over the pairs in the order given.** A pair can be read before its prerequisite's finish is final. Let them run `chain-listed-backwards`.
- **Starting from the earliest prerequisite finish.** A course waits for the last of its prerequisites, not the first. Let them run `diamond`.

## Prerequisites

- Graphs as lists of links, and counting incoming links.
- A queue, and visiting items in the order they become ready.
- Taking the maximum over a set of values.
