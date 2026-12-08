## Pattern

Assign items to people one at a time, where the state of the search is the set of items already used. Store the best cost for each set once.

## Key insight

Which worker comes next depends only on how many bikes are taken. So the set of taken bikes, written as a bit mask, is all the state you need. Two routes to the same set need only the cheaper one.

## Questions that lead there

1. How many ways are there to hand out the bikes? Which of them do the same work twice?
2. Does the order of the bikes given so far change what is left to do?
3. What single number describes the state after some workers are served?
4. How do you know which worker is next from that state?
5. If you choose the nearest free bike for each worker in turn, what does a bike taken early cost a worker later? Let them run `greedy-trap`.
6. Two workers may share a nearest bike. Can they both ride it? Let them run `shared-bike`.

## Traps

- **Taking the nearest free bike each time.** Ask what a worker's choice costs the workers after it. Let them run `greedy-trap`.
- **Letting two workers take one bike.** Ask whether a bike can be given to two people. Let them run `shared-bike`.
- **Reading the answer from the full set of bikes.** Ask: "When there are fewer workers than bikes, which mask is the answer?" Let them run `spare-bikes`.

## Prerequisites

- Bit operations: testing, setting and counting bits.
- Dynamic programming over a table with one entry per state.
- The idea of trying every assignment and why that grows too fast.
