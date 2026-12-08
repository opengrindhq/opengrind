## Pattern

Finding the latest event inside one calendar year, when the events carry full timestamps and some fall outside that year.

## Key insight

A timestamp is text, so it sits inside a year only when it is at or after the year's first moment and before the next year's first moment. You cannot name the last moment of the year by a date, because a login at 15:20 on 31 December is still in the year. Once the right rows are kept, the latest login per patron is a plain maximum.

## Questions that lead there

1. In the example, which logins belong to 2020? Say why for each one you keep.
2. Ada logged in at 22:10 on 31 December 2019. What stops that login from counting?
3. Look at the 1 January 2021 login of Ada. What is the first moment that must be rejected?
4. Suppose a login is at 15:20 on 31 December 2020. Does a test that stops at the date 31 December keep it?
5. Once only the 2020 logins are left, what does one row per patron need you to do?
6. What happens to a patron who has no login in 2020 at all? Does that patron appear in your answer?
7. Does the order in which the rows were inserted change which login is the latest?

## Traps

- **Stopping at the date.** They write a range that ends on the date 31 December. Ask: does a login at 15:20 on 31 December pass your test? Let them run `year-end-edge`.
- **Keeping 2021 logins.** They keep everything from 1 January 2020 onward. Ask: what does Cy's only login say about whether she belongs? Let them run `outside-only-user`.
- **Forgetting the start of the year.** They trust the year but miss the moment it begins. Ask: is 31 December 2019 at 23:59:59 in 2020, and how would your test know? Let them run `year-start-edge`.

## Prerequisites

- Comparing dates and times stored as text.
- Grouping rows by one column and taking a maximum.
- Filtering rows with WHERE and AND.
