## Pattern

Counting the different people active on each day of a fixed run of dates.

## Key insight

Each day counts members, not check-in rows. A member who came in five times on one day still counts once, and the window has exactly the days you are given, both ends included.

## Questions that lead there

1. Take the example table. How many check-in rows are there on 31 May, and how many different members are they?
2. On 31 May, member 7 checks in once. What would your count show if a member had checked in twice that day?
3. The window runs from 2 May to 31 May. Is 1 May in it? Is 31 May in it?
4. Check-in 6 is on 31 May at 19:50. What does your filter do with it if it compares the whole timestamp with the date 2026-05-31?
5. How could you turn each check-in into its day, without the time, so that every check-in on one day looks the same?
6. Once each check-in has a day and a member, what do you need to do for each day to get the number of members?
7. Should a day with no check-ins appear in your answer?

## Traps

- **Counting rows, not members.** They count check-ins and get a total that is too big. Ask: "How many rows does 10 May give, and how many members is that?" Let them run `repeat-visits`.
- **Missing an end of the window.** They leave out the first or last day. Ask: "Is 2 May in the window? Is 31 May?" Let them run `first-and-last-day`.
- **Reaching one day too far back.** They take in the day before the window. Ask: "Which day is the first one the window should keep?" Let them run `day-31-back`.
- **Comparing the whole timestamp with a date.** Check-ins on the last day drop out, whatever their time. Ask: "How does a check-in at 23:59 on 31 May compare with the bare date 2026-05-31?" Let them run `late-last-day`.

## Prerequisites

- Filtering rows by a range of dates.
- Reading a timestamp stored as text.
- Grouping rows and counting them.
- Telling a row count apart from a count of different values.
