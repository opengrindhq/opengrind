## Pattern

A share of people who came back on the day after their first one, from a table of events: one row for each person first, then a test on one exact date, then a count of people over a count of people.

## Key insight

The table holds check-ins, but the share is about members, so make one row for each member before counting. That row holds the earliest date, which fixes the one day the member must come back on. The same list of members is the bottom of the share, so nobody who stayed away is lost.

## Questions that lead there

1. Three members have nine check-ins between them. Which members came back on the day right after their first day, and what share is that? (picture: who-counts)
2. Member 2 has two check-ins on the first day. How would you get one row for each member, with their earliest date? (picture: day-wanted)
3. Member 1 started on 30 April. Which single day must they come back on, and how do you get it from the first day? (picture: day-wanted)
4. Suppose any later check-in counts. Which members pass now, and which of them shouldn't? (picture: which-return)
5. Member 3 came on 8 May and on 9 May. Why doesn't that count? (picture: which-return)
6. Put each check-in beside the day its own member needs. Which rows have equal dates, and why must the member match too? (picture: find-day)
7. Two rows are left, and both are member 1. How many members is that, and how do you make the count say so? (picture: find-day)
8. What does SQLite give for one whole number divided by a larger one, and how do you keep the decimals? (picture: divide)
9. What goes at the bottom of the share: check-ins, members who returned, or all members? Work out each one. (picture: divide)
10. Nobody came back in one table, and another table is empty. What should each give, and why do they differ? (picture: no-returns)
11. How could a one or a zero for each member give the same share? (picture: flags)

## Traps

- **Counting a return after a gap.** Any later check-in is taken as a return. Ask: "A member came back two days after the first check-in. Does that count?" Let them run `gap-two-days`.
- **Counting any two days in a row.** Each check-in is compared with the day after it, so two days in a row late in the table count too. Ask: "Which day must the two days start from?" Let them run `two-days-later-on`.
- **Counting next-day rows.** A member with two check-ins on the next day is counted twice. Ask: "How many rows does your join give for that member?" Let them run `two-days-later-on`.
- **Counting first-day check-ins.** A member with several rows on the first day gets several votes. Ask: "How many rows describe one member's first day?" Let them run `several-logins-first-day`.
- **Dividing by the returners only.** The members who stayed away are lost in the join, so the bottom is too small. Ask: "What is the bottom of your share when nobody came back?" Let them run `nobody-returns`.

## Prerequisites

- Grouping rows and taking the smallest value in each group.
- Joining two tables on more than one condition.
- Adding one day to a date stored as text.
- Dividing one count by another as a decimal, and rounding it.
