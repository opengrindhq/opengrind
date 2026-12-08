## Pattern

Reachability over a directed graph: rooms are nodes, and each key is an arrow to the room it opens.

## Key insight

A key is only useful once you have entered the room that holds it. So the set of rooms you can enter only grows, and a room needs to be processed just once. Any search that marks rooms as it enters them and never revisits one finds exactly the rooms reachable from room 0.

## Questions that lead there

1. Which rooms are open at the start? Which keys can you use right away?
2. A key you pick up in room 1 can open a room. Should you use it?
3. Can the set of entered rooms ever shrink?
4. If you enter a room twice, does it add anything the second time?
5. How many times can each room be pushed, if you mark it when you enter it?

## Traps

- **Checking only that every room is named by some key.** Ask whether a room that holds the only key to another room can itself be reached. Let them run `two-cycles-trap`.
- **Using only room 0's keys.** Ask what the keys found in room 1 are for. Let them run `one-hop-trap`.

## Prerequisites

- Graphs as lists of neighbours, and a graph walk from one starting node.
- A stack or queue, and a set or boolean array that records what has been seen.
