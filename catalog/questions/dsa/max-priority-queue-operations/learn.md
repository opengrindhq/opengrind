## Pattern

Pushes and pops arrive mixed together, and each pop needs the largest value waiting now: keep the values in a max-heap.

## Key insight

A pop needs the largest value, not the whole order. If no value is larger than its parent, the largest is always on top. A push or a pop puts one value out of place, and that value moves along one path, so each costs O(log n).

## Questions that lead there

1. Show `question`. After the first three operations, what should the pop report? What is still waiting?
2. Show `scan`, then step to its first pop. How many values did it read? What did it keep for the next pop?
3. Step to the end. With 50,000 pushes and then 50,000 pops, how many values would the first pop read?
4. Does a pop ever ask for the second largest value? So how much order do we need?
5. Show `heap-ops` at its start. If no value is larger than its parent, where must the largest one be?
6. Step to push 7, then to push 9. Which values was the new one compared with?
7. Step to a pop. The top is gone. Why put the last value there, and not the larger child?
8. Show `sink` and step until 3 is blue. Can we swap now? What happens to 9 if we do? Show `left-only` to check.
9. Show `one-path`, first one tree, then the other. Which positions are never read? If the number of values doubles, how much longer is the path?

## Traps

- **Reporting the value pushed last.** Ask: "Is the newest value always the largest?" Let them run `lifo-trap`, where the answer is 9 and not 4.
- **Looking at one child only.** Ask: "Which child will end up under the one that moves up?" Let them run `right-child-trap`, where the second pop must report 9 and not 3.
- **Popping an empty queue.** Ask: "What is on top when nothing is left?" Let them run `drain-to-empty`.
- **Treating 0 as empty.** Ask: "Is a 0 on top a value, or a sign that nothing is left?" Let them run `zeros-and-empty-pops`.

## Prerequisites

- Arrays, and swapping two positions.
- A binary tree: parent, child and level.
- Why a tree of `n` values, filled level by level, has about log₂ n levels.
