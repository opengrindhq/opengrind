## Pattern

Breadth-first search with a queue, where each step is one bus ride. The things searched are buses, not stops.

## Key insight

Buses are taken in order of rides, so the first one taken that serves the target gives the fewest. A map from each stop to its buses finds the next buses, and each stop's list is read only once.

## Questions that lead there

1. Show `question`. Which buses can you board at the source? What is one way to the target?
2. Riding one bus past ten stops costs how much? So what should you count, stops or buses?
3. Which buses need exactly one ride? Which need two?
4. How would you find them with no cleverness? Show `rounds`, then step through it.
5. How many looks did that take, and how many ended in a ride?
6. What if you took each bus only once? Show `pairs`, then step through it.
7. Why does the front bus have to be the one with the fewest rides?
8. Bus 2 was tested twice there. What would tell you at once which buses you can change to at a stop?
9. Show `by-stop`, then step through it. Why is it safe to skip a crossed-out stop?
10. When a bus serves the target, why can't a bus still waiting do better?

## Traps

- **Assuming two rides are always enough.** Ask how many buses a chain of three needs. Let them run `chain-of-three`.
- **Boarding only the first bus at the source.** Ask what else stops there. Let them run `dead-end-first`.
- **Taking the first bus in the input that serves the target.** Ask whether an earlier place in the list means fewer rides. Let them run `farther-bus-listed-first`.
- **Forgetting that the source can be the target.** Ask how many rides standing still takes. Let them run `same-stop`.
- **Reading a stop's list again on every visit.** The answer stays right, but a busy stop is read hundreds of times. Ask what a second reading could add.

## Prerequisites

- A queue, where the first in is the first out.
- Breadth-first search on a graph, and why it finds the fewest steps.
- A hash map from a key to a list of values.
