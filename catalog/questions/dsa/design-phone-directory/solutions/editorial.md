## Look through the numbers from the start on each get

Keep one flag for each number saying whether it is taken. get looks from 0 upward for the first free number, marks it taken and returns it. check reads one flag, and release clears one. This is correct and easy to check by eye. But get may have to pass over every taken number before it finds a free one, so with thousands of numbers taken, each get costs O(maxNumbers). Across 20000 calls that adds up to a very large amount of scanning.

## A counter for untouched numbers and a min-heap of released ones (optimal)

Two facts make get cheap. First, numbers that have never been handed out are all free, and they sit above every number that has been handed out. So one counter, `fresh`, can mark where the untouched numbers begin. Second, every released number is below `fresh`, since only handed-out numbers can be released. So the released numbers can go in a min-heap, and its smallest item is the smallest free number below `fresh`.

get takes the heap's smallest number if the heap is not empty. Otherwise it takes `fresh` and moves the counter up. If neither is available, it returns -1. release only acts on a number that is currently taken, so a number is never in the heap twice. check reads one flag.

Walking the first example, a directory of three numbers:

| Call | Taken | Heap | fresh | Returns |
|---|---|---|---|---|
| get | 0 | | 1 | 0 |
| get | 0, 1 | | 2 | 1 |
| check(2) | | | | true |
| get | 0, 1, 2 | | 3 | 2 |
| get | 0, 1, 2 | | 3 | -1 |
| release(1) | 0, 2 | 1 | 3 | |
| check(1) | | | | true |
| get | 0, 1, 2 | | 3 | 1 |
| get | 0, 1, 2 | | 3 | -1 |

get is O(log n) and release is O(log n) for the heap push. check is O(1). The space is O(maxNumbers) for the flags and the heap.
