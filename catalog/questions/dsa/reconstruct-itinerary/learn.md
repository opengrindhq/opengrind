## Pattern

A walk on a graph where every edge must be used exactly once (an Eulerian path). The walk is simple. The trick is to write the answer from its last stop, with a stack.

## Key insight

A walk that gets stuck can only be at the trip's last stop, because every other airport has a ticket out for each ticket in. So write that airport last, step back, and let any leftover ticket start a detour that fits in before it.

## Questions that lead there

1. Show `question`. How many airports does the answer hold for five tickets?
2. Which ticket would you fly first from each airport, and why? Show `stranded`, then step through it.
3. Which tickets are left over, and at which airport do they start?
4. Think of an airport in the middle of a trip. How do its tickets in compare with its tickets out?
5. So which airport is the only one where a walk can get stuck?
6. You now know the last stop. Where in the trip do you write it, and where do you look next? Show `from-the-end`, then step through it up to `BOS`.
7. `ATL` still has a ticket. Must it be flown before or after the part already written in?
8. Where does that detour have to end? Step on until `ATL` is written in.
9. The code adds each finished airport to the end of a list. What must it do before returning?

## Traps

- **Stopping at the first dead end.** Ask: "What happens to the tickets you have not used?" Let them run `dead-end-trap`.
- **Taking the largest destination first.** Ask: "Does the problem want the first or the last trip alphabetically?" Let them run `largest-first-trap`.
- **Trusting the smallest ticket at an airport you must come back to.** Ask: "AAA has two onward tickets. Does the smaller one lead to a dead end?" Let them run `return-then-onward`.
- **Forgetting to reverse.** Ask which airport was written in first. Let them run `example-3`.

## Prerequisites

- Graphs as lists of edges, and adjacency lists built from them.
- A stack, and the idea of a depth-first walk.
