## Pattern

Counting rows into two groups by a rule on a date and time, where one group may be empty.

## Key insight

The rule looks at the day, not the clock. A job sent at 23:59 on a Friday is still a Friday job. When you count, make sure an empty group still shows as zero, not as nothing.

## Questions that lead there

1. Look at the example. Which jobs fall on a Saturday or a Sunday, and which fall on a working day?
2. Job 1 was sent in at 09:15 on a Friday. Does its time of day change which group it goes in?
3. Now take job 4, sent in at 08:00 on a Saturday. Which part of its timestamp decides its group?
4. Suppose every job in a table fell on a Monday. What would you want the weekend count to show?
5. What does your query return on a table with no rows at all?
6. Which part of a date tells you the day of the week, and which part tells you the day of the month?
7. Take 31 January and 1 February. Is the day of the month enough to tell you which of these two days is a weekend?

## Traps

- **Counting Friday evening as a weekend.** Ask: "Does Friday at 19:00 belong to the weekend, or to Friday?" Let them run `friday-night-evening`.
- **Losing the weekend count when it is empty.** Ask: "What does your result show when no job falls on a weekend?" Let them run `no-weekend-tasks`.
- **Reading the day from the day of the month.** Ask: "Which day of the week is 1 February, and does your rule know?" Let them run `month-boundary-week`.

## Prerequisites

- Reading a date and time stored as text.
- Sorting rows into one of two groups with a condition.
- What a count returns when no rows match.
- Days of the week, and which days make up a weekend.
