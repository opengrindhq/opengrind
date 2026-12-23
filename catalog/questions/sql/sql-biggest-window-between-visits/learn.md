## Pattern

Compare each row with the next row of the same group, where the last row is compared with a fixed end date.

## Key insight

Every visit day has exactly one gap: to the member's next visit day, or to 30 June 2026 if there is none. Put that second date on the same row, and the gap is one subtraction. The longest gap is then the largest value per member. Late visits must go first, or one of them becomes somebody's next day.

## Questions that lead there

1. Look at the visits (picture: visits). Take member 21. How many visit days are there, and how many gaps?
2. Where does member 23's only gap end, and why does member 24 have none? (picture: visits)
3. Which rows should go before we count anything, and which two rows say the same thing? (picture: counted-days)
4. To measure a gap, a row needs two dates. Where is the second one, and how can we bring it onto the row? (picture: next-days)
5. What does a member's last visit day get, and what should stand in for it? (picture: next-days)
6. Every visit day now has its gap. How do we get one row for each member? (picture: longest)
7. Suppose we only compared one visit with the next. Which members would come out wrong, and why would member 21 still look right? (picture: no-last-gap)
8. Member 22 also came in on 6 July. What goes wrong if we drop that row only at the end? (picture: late-visit)

## Traps

- **Stopping at the last visit.** The candidate finds the next day but puts nothing in its place when there is none. Ask: "What happens to the days after a member's last visit?" Let them run `last-gap-longest`.
- **Pairing days with a join.** The candidate joins each visit day to the next one, so a member with one visit day has no pair and disappears. Ask: "A member comes in twice on one day and never again. Which rows does your join give?" Let them run `same-day-visits`.
- **Dropping late visits at the end.** The candidate finds the next day while the July visits are still there. Ask: "Member 14 comes in on 5 June and on 2 July. What is the next day after 5 June in your query?" Let them run `after-end-date`.

## Prerequisites

- Filtering rows, and removing repeated ones with DISTINCT.
- Grouping rows and taking the largest value of each group.
- What a window function is, at least in outline.
- What NULL does in a subtraction and in MAX.
