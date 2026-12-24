## Pattern

Reachability in a directed graph: rooms are nodes, and each key is an arrow to the room it opens. Search outward from room 0.

## Key insight

A room's keys never change, so each room needs reading only once. Keep the rooms that are open but not yet read, and mark each room when it is first opened.

## Questions that lead there

1. Show `question`. Which keys can you use right away?
2. Room 3 holds the key to room 6. Is that key any help to you?
3. How would you find every room you can enter, with no cleverness at all? Show `sweeps`, then step through it.
4. Room 4 opened in the first sweep. Why did we need a second one?
5. How many times were room 0's keys read? Did a later read tell us anything new?
6. So what could we write down, to read each room only once? Show `search` at its start.
7. Step through `search`. What happens when a key opens a room we have already marked?
8. The stack is empty and two rooms are still locked. How do we know they can never open?
9. How many times can a room go on the stack? How many times is a key read?

## Traps

- **Checking only that every room has a key somewhere.** Ask: "Where is that key, and can you get to it?" Let them run `two-cycles-trap`.
- **Using only room 0's keys.** Ask what the key found in room 1 is for. Let them run `one-hop-trap`.
- **Stopping after one sweep.** Ask what happens when a room opens after the sweep has passed it. Let them run `backward-chain`.
- **Not marking rooms.** Ask what happens when keys lead round in a loop. Let them run `cycle-all-reachable`.

## Prerequisites

- Graphs as lists of neighbours.
- A stack, and a set or a list of true and false values to mark what has been seen.
