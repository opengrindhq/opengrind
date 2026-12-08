## Pattern

A walk where each choice depends on the one before, and many walks lead to the same place.

## Key insight

The frog's options depend only on where it stands and how it got there, which is captured by its last jump. So each stone can be described by the set of last-jump lengths that reach it. Work through the stones in order, and each pair is handled once.

## Questions that lead there

1. Does the frog's future depend on its whole history, or on something smaller?
2. Two routes land on the same stone. When can you be sure they have the same options after that?
3. For a stone, what do you need to remember about the ways the frog can have arrived there?
4. From a stone with a last jump of k, which stones can the frog reach next, and with which last jumps?
5. In what order should the stones be handled, so every stone is complete before you use it?
6. Can a jump to a stone be any length, or are some lengths impossible to reach?

## Traps

- **Always taking the longest jump.** Ask what happens if a shorter jump from the same stone would keep the route open. Let them run `greedy-longest-trap`.
- **Never shortening a jump.** Ask whether the route could need a jump shorter than the last one. Let them run `never-shorter-trap`.
- **The first jump.** Ask how long the first jump must be, and which stone it can reach. Let them run `two-stones-far`.

## Prerequisites

- Sets, and looking up a value by its position with a hash map.
- Working through states in an order that makes each one ready before it is used.
- Recognising repeated subproblems, so the same work is not done twice.
