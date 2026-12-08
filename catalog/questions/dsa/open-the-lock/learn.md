## Pattern

A set of states joined by single moves. Find the fewest moves from one state to another, with some states forbidden.

## Key insight

Every turn costs the same, so the first time you reach a code, you reached it by a shortest route. Searching outward one turn at a time, and never revisiting a code, finds the answer without comparing costs.

## Questions that lead there

1. What does one turn change, and how many codes can one code reach in one turn?
2. If you list the codes reachable in one turn, then two turns, and so on, what do you learn about the target?
3. Why does it not matter which of two routes with the same number of turns you take?
4. How do you keep a code from being visited twice, and where should you mark it?
5. What happens to a dead end when you meet it on the way?
6. If the target is never reached, how do you know, and what do you return?

## Traps

- **Forgetting the dead start.** The lock jams before the first turn. Let them run `start-blocked`.
- **Forgetting the wrap.** A dial turns from 9 to 0 and back. Let them run `wrap-to-nine`.
- **Counting the turns without the dead ends.** Ask: "Could a dead end sit on every shortest route?" Let them run `walled-last-wheel`.
- **A walled-in target.** Ask: "If every neighbour of the target is a dead end, what is the answer?" Let them run `walled-target`.

## Prerequisites

- A queue and a set of visited items.
- Turning a digit with wrap-around, for example with a remainder after adding.
