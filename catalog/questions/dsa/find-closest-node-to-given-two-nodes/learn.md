## Pattern

Follow the single chain of roads from each start, then compare the two results city by city.

## Key insight

Every city has at most one road out. Each start therefore follows one path, so one walk can measure the trip to every city on it. Two lists of trip lengths are enough to answer the whole question.

## Questions that lead there

1. If every city could have two or three roads out, would one walk from each start still be enough? What changes?
2. With at most one road out per city, how many different paths can leave node1?
3. Once you know the trip length to each city from both starts, what else do you need in order to choose?
4. When the two trips differ, which number decides the winner: the total, or the longer of the two?
5. What should a walk do when it runs into a loop it has already passed?
6. If two cities tie, which one does the statement want?

## Traps

- **Taking the first shared city.** Ask whether a later city on a loop could be closer to both starts. Let them run `loop-first-meet`.
- **Adding the two trips.** Ask which of the two trips the statement cares about. Let them run `sum-trap`.
- **Ties on a loop.** Two cities can tie on the longer trip. Ask which one the statement wants. Let them run `two-cycle-tie`.
- **No shared city.** Ask what the answer is when the two starts reach different cities. Let them run `split-chains`.

## Prerequisites

- Following pointers from one item to the next.
- Arrays indexed by city number.
- Spotting when a walk has gone round a loop.
