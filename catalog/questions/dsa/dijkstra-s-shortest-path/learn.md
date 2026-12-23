## Pattern

The least total cost from one point to every other, where no link costs less than zero: Dijkstra's algorithm, finishing the nearest point first.

## Key insight

The unfinished town with the smallest known time is final. Any other way in comes through another unfinished town, which is no nearer, and no road takes less than 0 minutes. So finish it, and use its roads to improve its neighbours.

## Questions that lead there

1. Show `question`. How long does the direct road from town 0 to town 1 take? Is there a quicker way?
2. So can you trust the first time you find for a town? When may you write a smaller one?
3. Show `scan` at its start and take the first step. Three more towns now have a time. Which of those times can never fall, and why?
4. What would a road of negative time do to that argument?
5. Step through `scan`. Why does town 1 fall from 7 to 5, and why does town 3 keep its 8?
6. Look at the grid of reads. How much does each round read to pick one town? What is that for 10,000 towns?
7. What could hand you the smallest waiting time without reading them all? Show `heap`, and step until the 5 goes in.
8. The 7 for town 1 is still in the heap. What should happen when it reaches the front? Step on and check.
9. The heap is empty at the end. What does that say about town 5?

## Traps

- **Reading roads in one direction only.** Ask: "Can you drive the road from its second town to its first?" Let them run `one-way-trap`.
- **Counting roads instead of minutes.** Ask: "Is the route with fewer roads always the quickest?" Let them run `weights-ignored-trap`.
- **Finishing a town when it goes into the heap.** Ask what time town 1 would keep on `example-4`: 7, not 5.
- **Leaving out the skip.** The answers stay right, but old entries try the same roads again. Ask what the crossed entry in the heap picture would do without it.

## Prerequisites

- A graph stored as a list of neighbours for each town.
- A min-heap: putting an item in, and taking the smallest out.
- Breadth-first search, which is the same idea when every road takes the same time.
