## Pattern

A share of people who did something on the next calendar day after their first action, where each person must count once.

## Key insight

Each member is one vote. Find the first day of each member, then ask only about the very next calendar day. Several check-ins on the first day must not add votes.

## Questions that lead there

1. In the example, which members checked in on the day after their first check-in? Name them.
2. Member 3 has three check-ins. How many of those rows fall on that member's first day, and how many members does that make?
3. Member 2 checked in on 1 February and never again. Does member 2 belong in the count of returners, in the total, or in both?
4. How many members are there in the example in all, and how many rows are there?
5. Suppose a member checked in on 4 February but not on 3 February. Does that member count? Why or why not?
6. Take the example by hand. Divide the returners by the members. What is the answer, and how many decimal places do you keep?
7. What should your one row hold when the table is empty?

## Traps

- **Counting a return after a gap.** They take any later check-in as a return. Ask: who came back two days after their first check-in, and does the statement count that? Let them run `gap-two-days`.
- **Counting every first-day check-in.** A member with several first-day rows gets several votes. Ask: how many rows describe member 3's first day in the example? Let them run `several-logins-first-day`.
- **Dividing by the returners only.** They lose the members who did not return, often through an inner join. Ask: what is the bottom of your fraction when nobody came back? Let them run `nobody-returns`.

## Prerequisites

- Grouping rows to find the earliest date for each group.
- Adding one day to a date stored as text.
- Dividing one count by another and rounding the result.
- Knowing that an empty table can give NULL as the answer.
