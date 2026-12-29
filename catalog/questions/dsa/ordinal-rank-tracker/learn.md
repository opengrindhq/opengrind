## Pattern

Two heaps: cut the ranking at the position being asked for, and keep only the two places beside the cut ready to read.

## Key insight

The position asked for moves one place down on each query. So keep the best k places on one side, with the weakest of them on top, and everything else on the other, with the strongest on top. A query moves one place across, and that place is the answer. An add puts the new place on the best side, then moves the weakest one out.

## Questions that lead there

1. Show `question`. What does each call ask, and what must the tracker remember between calls?
2. What is the plainest way to answer a query? Show `sort-each-query`, then step through it.
3. Compare the last two queries. What did the second sort learn that the first one hadn't?
4. How far does the position move from one query to the next? So which places does the next query depend on?
5. Cut the ranking just after the position read. What do you call the places before the cut, and does their order matter?
6. A query comes and nothing was added. Which one place has to cross the cut?
7. Show `two-sides` and step to the first query. Why is the place that crossed also the answer?
8. Step to the add of lake. The best side may not grow, so who has to leave? Now step to cove and dune, and ask it again.
9. What do you need from each side, at every step? Which structure gives you that without sorting?
10. Two places have the same score. Which one is the weaker? Show `score-only-trap`, then step through it.
11. What do `add` and `get` cost now?

## Traps

- **Names left out.** Comparing by score alone leaves equal places in whatever order they fell. Let them run `trap-tie-by-name`.
- **The tie the wrong way round.** Pairs of score and name in a min-heap put the smaller name on top. The weakest needs the larger name. Let them run `all-equal-scores`.
- **A new place put straight in the rest.** Then a better place can't push a weaker one out of the best side. Let them run `example-4`: the second query gives park, not cove.
- **Strongest on top on both sides.** Then every query reads the best place of all. Let them run `falling-scores`.
- **Sorting on every query.** It is right but too slow. Let them run `long-session` and see the time.

## Prerequisites

- A heap: a structure that keeps its smallest (or largest) item on top, and adds or removes an item in O(log n).
- Your language's heap with your own order: a class with `__lt__` for `heapq` in Python, a comparator for `priority_queue` in C++ and `PriorityQueue` in Java. JavaScript has none built in, so you write a small one.
- Comparing by two keys: score first, then name.
