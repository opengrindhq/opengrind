## Pattern

Write a tree down as a walk, so that every path becomes one stretch of a row. Then answer all the queries by moving one stretch, in an order that keeps its moves few. This is Mo's algorithm on a tree.

## Key insight

Write each city down when the walk enters it and again when it leaves it. Between leaving one end of a path and entering the other, the path's cities stand once and side branches stand twice. Only the meeting city is missing. So moving an end by one position starts or stops counting one city, and a tally of types keeps the count right.

## Questions that lead there

1. Show `question`. Which cities are on the path from 2 to 3, and how many different types do they have?
2. How would you list the cities on one path, if you knew each city's parent?
3. Show `climb`, then step through it. Why is the first count too small, and why is the second right anyway?
4. How many steps could 100,000 queries take on 10,000 cities?
5. Suppose the next path differs by one city. What must you remember to fix the count without reading the rest?
6. Show `walk`, then step through it. What stands between a city's two places in the row?
7. Show `stretch`, and step to the first blue stretch. Which city of the path is missing, and why?
8. Step to the last one. Why does city 4 stand there twice, and what should we do with it?
9. Show `slide`, then step through it. When does a city coming in make the count go down?
10. The stretch fits the query. When does the meeting city add one, and when does it add nothing?
11. Must the queries be answered in the order asked? Show `order`. Why isn't sorting by left end enough?
12. Inside one block, how far can the left end move for each query? How far can the right end move in the whole block?
13. Every query still needs its meeting city. How could a climb of 1,000 roads take about 10 jumps?

## Traps

- **Leaving out the meeting city.** It is never in the stretch, unless it is one of the two ends. Let them run `lca-type-trap`.
- **Always adding one for the meeting city.** Its type may already be in the tally. Let them run `star-six`.
- **Counting cities that stand in the stretch twice.** They are on a side branch. Let them run `example-1`.
- **Starting where the first city is entered.** Then that city stands in the stretch twice and stops counting. Let them run `lca-type-trap`.
- **Always starting where the first city is left.** When that city is the meeting city, the stretch must start where it is entered. Let them run `endpoint-is-lca`.
- **Returning the answers in the order they were worked out.** Store each under its query's own number. Let them run `path-of-eight`.

## Prerequisites

- Walking a tree with a stack.
- Counting equal items with a tally.
- A stretch of a row with two ends that move one position at a time.
- Sorting by more than one rule.
