## Pattern

A min-heap of size k. Find one place in an order without sorting everything, by keeping only what can still matter.

## Key insight

Once k kept values are at least as big as some value, that value is never needed again. So keep the k largest seen so far. The smallest of them is the bar a new value must beat.

## Questions that lead there

1. Show `question`. Which value is in place 3, and how did you count the two 9s?
2. How would you find it with no cleverness at all? Which position in the sorted copy holds place k?
3. What if we removed the repeated values first?
4. What does sorting cost, and how much of that order did we need?
5. Show `three-bigger` up to the bigger ones. Three values bigger than 2 have gone by. Can 2 still be in place 3?
6. Could a later value bring it back? Now show the finished value.
7. So which values are worth keeping as you go? Show `rising-bar` at its start.
8. Of the values you keep, which one decides whether a new value gets in? Step through until the heap is full.
9. Which structure gives you the smallest value at once, and lets you replace it cheaply?
10. Step through the rest. Why does the bar never go down?
11. After the last value, where is the answer?

## Traps

- **Counting distinct values.** Ask whether a repeated value takes one place or several. Let them run `trap-duplicates`.
- **Off-by-one index.** Ask which index holds the second largest value in a sorted list that starts at zero. Let them run `one-off-index`.
- **Comparing before the heap is full.** Ask what should happen to a small value while there is still room. Let them run `two-values-k-two`.
- **Using a max-heap of the kept values.** Ask which kept value has to leave when a bigger one arrives, and whether it is on top. Let them run `unsorted-middle`.

## Prerequisites

- Sorting and what it costs.
- Heaps, also called priority queues: reading the smallest value and replacing it.
