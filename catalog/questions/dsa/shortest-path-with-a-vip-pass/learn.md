## Pattern

Shortest path over states: Dijkstra's algorithm on pairs of a city and the state of the pass.

## Key insight

The city alone doesn't fix what the next step costs. The city and the state of the pass do: unused, just used, or spent. So two trips compete only when both match, and then the smaller total wins. Treat each pair as a place of its own, and an ordinary shortest-path search works.

## Questions that lead there

1. Show `question`. Pick a trip and add it up without the pass. Now use the pass on one step. Which charges change?
2. Where would you like to use the pass, and what does the next city do to that wish?
3. Suppose you keep only the smallest total for each city. Show `one-total`, then take the first step. Which total was thrown away, and what did that trip still have?
4. Step on to the end. Why is the answer too high?
5. Two trips are in the same city. What else must match before you can drop the dearer one?
6. How many states can the pass be in? Is "used" one state or two?
7. From each state, what does leaving cost, and which state comes next? Show `step-rule`, one stage at a time.
8. Now each city has three totals. Show `settle` at its start. Which total do you take first, and why is it safe to call it final?
9. Step through it. City 1 is taken twice. What can the second trip do that the first can't?
10. City 3 gets a total early on. Why don't we stop there?
11. What if the destination is never taken?

## Traps

- **Keeping one total for each city.** The smallest one may have used the pass already. Let them run `example-4`.
- **Forgetting the doubling.** Ask what leaving the next city costs after the pass. Let them run `doubled-next-trap`.
- **Doubling the wrong city.** The city left with the pass is free, and the one after it is doubled. Let them run `example-4`.
- **Doubling every city after the pass.** Only the first one is doubled, so just used and spent are different states. Let them run `only-one-doubled`.
- **Stopping at the first total for the destination.** A smaller one may come later. Let them run `example-4`.
- **Forcing the pass to be used.** With the same start and destination there is no step to use it on. Let them run `same-city`.

## Prerequisites

- A graph as a list of roads for each city, with roads that run both ways.
- Dijkstra's algorithm with a heap, and why it needs steps that cost 0 or more.
- Breadth-first search over pairs, such as a place and a key held.
