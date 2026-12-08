## Pattern

Arrange edges of a directed graph into one walk that uses each edge once. The walk can only be found from the right start, and a greedy walk can strand edges.

## Key insight

A walk that gets stuck is stuck at the end of the line. Back up from there, and fold in each loop still unused along the way. Writing the numbers down as you back up gives the line in reverse.

## Questions that lead there

1. Draw each pair as an arrow. What would one valid line look like?
2. For each number, how many arrows leave it and how many arrive? What does that say about the start and the end?
3. Pick the first pair and follow arrows. What happens when you reach a number with nothing leaving it?
4. Some arrows may still be unused at that point. Where on the walk could you add a loop?
5. Why does the order of finishing give the line in reverse?
6. What changes if every number has as many arrows leaving as arriving?

## Traps

- **Starting from the first pair.** Ask which number has one more arrow leaving than arriving. Let them run `start-in-middle`.
- **Taking the first arrow each time.** Ask what happens when the walk reaches a dead end early. Let them run `dead-end-trap`.
- **Forgetting to reverse.** Ask in which order the numbers were finished. Let them run `two-pairs` and read the output.
- **Loops that cannot be reached.** A loop that starts in the middle of the line must be folded in. Let them run `spliced-tail`.

## Prerequisites

- Directed graphs and in-degree and out-degree.
- Depth-first search with an explicit stack.
- Why a walk that uses every edge once needs the right start.
