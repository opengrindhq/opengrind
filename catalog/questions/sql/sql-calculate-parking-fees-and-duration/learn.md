## Pattern

Two groupings of the same rows in one answer: totals and a rate for each car, and the best lot for each car from totals per car and lot.

## Key insight

Turn each stay into whole minutes first. Add the minutes per car for the rate, and divide by 60 as a decimal only after adding. Add them per car and lot for the busiest lot, then take the most minutes, and on a tie the name that comes first.

## Questions that lead there

1. HK-7 has three stays and TW-3 has two. How many rows should each car have in the answer, and what goes in them? (picture: stays)
2. The two times are text. How would you get the length of a stay in minutes from them? (picture: minutes)
3. TW-3's two stays are equally long, but the subtraction gives two slightly different numbers. Where would that hurt, and what fixes it? (picture: minutes)
4. Which rows do you add together to get HK-7's total fee and total minutes? And how do you get from those two totals to a fee per hour? (picture: totals)
5. If you turn each stay into whole hours first, what does a stay of 45 minutes become? What happens to TW-3's rate? (picture: whole-hours)
6. HK-7's latest stay, and its longest, is in Mill. Is Mill where it spent the most time? (picture: lot-totals)
7. The totals per car don't mention a lot. What do you have to group by to compare the lots? (picture: lot-totals)
8. TW-3 has the same minutes in both lots. Which one does the statement ask for, and how do you sort one car's lots so that it comes first? (picture: pick)
9. You have the totals for each car and one lot for each car. How do you make sure each car gets its own lot in its row? (picture: answer)

## Traps

- **Counting whole hours.** Each stay is cut to whole hours before adding, so the rate comes out too high, or blank when no stay reaches an hour. Ask: "How many hours is a stay of 20 minutes?" Let them run `partial-hours`.
- **Taking the latest lot.** The lot of the last stay is not always the busiest. Ask: "How many minutes did the car spend in that lot, and in the others?" Let them run `several-lots`.
- **Breaking ties by the last name.** The lot that sorts last wins when two lots tie. Ask: "When two lots tie, which one does the statement name?" Let them run `lot-tie`.
- **Leaving the minutes unrounded.** Two equal stays differ by a tiny fraction, so the tie is missed. Ask: "What exactly does your query give for each of two stays of 15 minutes?" Let them run `short-stays-and-tie`.

## Prerequisites

- Subtracting two dates and times that are stored as text.
- Grouping rows and adding up within each group.
- Whole-number division, which drops the remainder.
- Sorting by one column and then by a second one to settle ties.
