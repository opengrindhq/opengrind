## Pattern

Two counts on one row, where a date decides which count a row belongs to: read the day of the week, mark the row for one of two columns, and count each column's marks.

## Key insight

The date decides the day, and the clock never does. Give each group a column of its own that holds a 1 for a job in the group and NULL for any other. A count of a column skips NULL, so a group with no jobs shows 0, even on an empty table.

## Questions that lead there

1. Here are six jobs. Using a calendar, which are weekend jobs, and what one row should come back? (picture: jobs)
2. The database only has text. What do you need to know about each date before you can sort the jobs, and how could a code for the day give it? (picture: day-code)
3. One job came in the last second of Friday and the next came a second later. Why do their codes differ? (picture: day-code)
4. Many people say the weekend starts on Friday evening. Which jobs would that move, and what does the task say about them? (picture: friday-evening)
5. Could you use the number of the day in its month instead? What happens on the first of February? (picture: month-end)
6. You know each job's kind. How do you get two numbers side by side on one row, reading the table once? (picture: two-counts)
7. What should a job put in the column it doesn't belong to, so that the count passes over it? (picture: two-counts)
8. Now every job is on a working day. What does grouping by the kind return, and what is missing? (picture: no-weekend)
9. The table has no rows. What does adding up ones and zeros give, and what does counting give? (picture: empty)
10. Can you write the day rule once, as a label, and count the labels afterwards? How do the two counts end up on one row? (picture: labels)

## Traps

- **Starting the weekend on Friday evening.** Jobs sent in after 18:00 on Friday move into the weekend count. Ask: "Which day does a job sent in at 19:00 on a Friday belong to?" Let them run `friday-night-evening`.
- **Using the day of the month.** A pattern of day numbers fits January and fails in February. Ask: "What does the day number 1 tell you, and is it always the same day of the week?" Let them run `month-boundary-week`.
- **Grouping by the kind of day.** The result has a line for each kind found, so a kind with no jobs has no line. Ask: "How many lines come back when a group has no jobs?" Let them run `no-weekend-tasks`.
- **Adding up ones and zeros.** The totals are right until the table is empty, and then both are NULL. Ask: "What do you get when you add up no numbers?" Let them run `empty-table`.

## Prerequisites

- Dates and times stored as text, and functions that read a part of a date.
- Giving a row a value from a condition, and what comes back when no condition is true.
- Counting a column: NULL is skipped.
- Grouping rows and counting each group.
