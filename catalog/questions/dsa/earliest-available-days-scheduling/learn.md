## Pattern

Mark first, then scan: one pass over the list to record what is blocked, one pass over the days to book the first free ones.

## Key insight

Each day needs one answer, blocked or free. Write those answers down in one pass over the list, and a single walk along the days does the rest. Counting distinct blocked days tells you early whether a schedule exists.

## Questions that lead there

1. Show `question`. Which days get an X here, and what does day 6 show?
2. How would you find out whether one day is free, with only the list?
3. Show `search-list`, then step through it. How many comparisons does a free day cost?
4. What is that for 100,000 entries and 100,000 days?
5. The same list is searched for every day. What could you write down so you only read it once?
6. Show `mark-days`, then step through it. What should the second 2 do to the free count?
7. How do you know, before booking anything, that no schedule exists?
8. Show `book-days`, then step through it. What two things must be true for a day to get an X?
9. Why are the days you book always the earliest free ones?
10. All the bookings are placed. Can you stop the walk there?

## Traps

- **Counting the list's length as blocked days.** Ask: "How many days does 3, 3, 3 block?" Let them run `duplicate-count-trap`.
- **Stopping at the last booking.** Ask: "What should the days after the last X show?" Let them run `front-free-only`.
- **Taking the last entry as the last day.** Ask: "Is the list in order?" Let them run `one-short-of-free`.
- **Returning a partly booked calendar.** Ask: "What if the days run out first?" Let them run `one-day-full`.

## Prerequisites

- Lists and a single pass over them.
- Asking a set, or a yes/no array, whether it holds a value.
