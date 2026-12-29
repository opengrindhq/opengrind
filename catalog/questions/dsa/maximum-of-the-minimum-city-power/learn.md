## Pattern

Binary search on the answer: try a target power, count the stations it needs with one greedy walk, and rule out every target on one side of it.

## Key insight

When the walk reaches a short city, every city to its left is settled. So its missing stations belong as far right as they can stand and still reach it, where they help the most cities still to come.

## Questions that lead there

1. Show `question`. How do you work out the power of one city? How would you do it fast for every city?
2. Placing stations is hard to search. What if I gave you a target power and asked only how many stations it needs?
3. Walk from the left. A city is short, and every city before it has enough. Where could the missing stations stand? Show `furthest-right`, one stage at a time.
4. Which of those places can never be worse than the others, and why?
5. Show `walk`, then step through it. Why does city 2 need nothing when its turn comes?
6. How would you find the best target now, with no cleverness at all? Show `raise`, then step through it. How many tries could that take when k is a billion?
7. Writing each new station onto every city it reaches is slow. What one number could you carry along instead, and when must it drop? Show `carry`, then step through it.
8. A target fits. What does that say about every lower one? And when one doesn't fit?
9. Where do `lo` and `hi` start, and why? Show `halve`, then step through it.
10. Why does `mid` round up here?

## Traps

- **Building in the short city itself.** Ask: "Which cities after this one could those stations also have reached?" Let them run `gap-trap`.
- **Capping the search at the largest power.** Ask what happens when there is one city and plenty of new stations. Let them run `example-2`.
- **Rounding mid down.** Ask what mid is when lo and hi are neighbours, and what moves if mid fits. Let them run `example-1`, where the loop never ends.
- **A note past the end of the row.** Ask where the note goes when the new stations reach beyond the last city. Let them run `example-1`.
- **Totals in 32 bits.** Ask how large one city's power can get when the range covers the whole row. Let them run `full-row`.

## Prerequisites

- Prefix sums, for the sum of any stretch of a list.
- Binary search on a sorted list.
- Marking where a range starts and ends, instead of writing to all of it.
