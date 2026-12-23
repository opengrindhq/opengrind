## Pattern

Finding which items had at least one event in a month, when the events carry dates as text and some also have a time.

## Key insight

A month ends just before the next one starts. As text, a showing on the evening of 31 March sorts after 2026-03-31, so a range that stops there loses it. Keep everything from the first day of March and before the first day of April. Then list each title once, because the rows are showings, not titles.

## Questions that lead there

1. Which titles should come back, how many times each, and why is each of the other films out? (picture: wanted)
2. The flag is in one table and the date in the other. What puts them on one row, and how many rows does a film with two showings get? (picture: paired)
3. Mossy Path has a small y and Blank Card has no flag. What does an exact test say for each? What does LIKE do with the small y? (picture: flag)
4. played_at is text. Which sorts first, 2026-03-31 or 2026-03-31 20:15:00, and why? (picture: last-day)
5. If the range stops at 2026-03-31, which film is missed? (picture: last-day)
6. What is the first day that is no longer in March? Should that day itself be let in? (picture: next-month)
7. After both tests, how many rows does Otter Tales have? What are the two reasons? (picture: once)
8. Suppose we ask each film once if it had a showing in March. Can a title still come back twice? (picture: exists)

## Traps

- **Stopping at the last day.** The range ends at 2026-03-31, so showings later that day are lost. Ask: "Does 2026-03-31 23:59:59 sort before or after 2026-03-31?" Let them run `month-end-timestamp`.
- **Ignoring capitals in the flag.** LIKE lets a small y in. Ask: "Does the statement count a small y?" Let them run `lowercase-flag`.
- **One row for each showing.** A film shown four times comes back four times. Ask: "How many rows does a film with four March showings give?" Let them run `repeated-showings`.
- **One row for each film.** Checking each film once stops repeats from showings, but not from two films with one title. Ask: "Two different films are called Otter Tales. How many rows do you return?" Let them run `one-of-each`.

## Prerequisites

- Joining two tables on a shared column.
- Filtering rows with WHERE, which keeps a row only when its test is true.
- Text is compared one character at a time, from the left.
- DISTINCT keeps one of each set of equal rows.
