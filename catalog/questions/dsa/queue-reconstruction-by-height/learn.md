## Pattern

Greedy: sort so that each person's place is settled the moment they go in, then insert them one at a time.

## Key insight

Place the tallest people first. Everyone already in line is then at least as tall as the next person, so `k` is exactly the index where that person goes. Shorter people placed later never change it.

## Questions that lead there

1. Show `question`. In the rebuilt line, who does `[3, 2]` count, and who does it skip?
2. Suppose the shortest person goes in first. Show `shortest-first`, then step through it. When does `[4, 0]` stop being right, and why?
3. Can a shorter person ever change the count of a taller one?
4. So who can go in first and be sure their place stays right?
5. Two people are the same height. Which one stands in front, and so which one goes in first?
6. With no cleverness, how would you find the right slot for the next person? Show `recount`, then step through it.
7. Compare each count with the number of the slot. Why are they always equal?
8. So where does a person with count `k` go? Show `tallest-first`, then step through it.
9. When someone goes in at the front, everyone else moves back. Why are their counts still right?

## Traps

- **Placing the shortest person first.** Ask who can still land in front of that person. Let them run `shortest-trap`.
- **Taking the larger count first among equals.** Ask which of the two can stand in line without the other in front. Let them run `tie-order`.

## Prerequisites

- Sorting by two things: height first, then the count.
- Inserting into a list at an index, and what that costs.
