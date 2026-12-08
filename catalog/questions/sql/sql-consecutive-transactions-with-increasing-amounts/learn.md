## Pattern

Finding unbroken streaks in dated values, one stream for each member. People call this gaps and islands.

## Key insight

First add each member's payments up per day. A run breaks on any paid day that does not fall exactly one calendar day after the previous paid day, or whose total is not strictly higher than the previous total. Mark each run start, number the runs for each member with a running count, then group by that number and keep the groups of at least three days.

## Questions that lead there

1. For AX1, what is the total on each day they paid in March? Which of those days sit side by side?
2. Take 1, 2 and 3 March. What makes 2 March continue the run that began on 1 March?
3. On 4 and 5 March the totals are 14.00 after 15.00 on 3 March, and then 14.00 again. What does that say about whether a repeated total is a rise?
4. Look at 5 March and 10 March. Is 10 March the day after 5 March? What happens to the run when a day is missing?
5. Every run has a first day. What must be true of a paid day that starts a new run for the member?
6. Once each run start is marked, how could you give every run its own number for one member, without mixing members?
7. With the runs numbered, which groups do you keep, and which two days are the first and last of each?

## Traps

- **Gap ignored.** They compare each total only with the previous paid day, whatever the date. Ask: What if one calendar day is missing between two rising payments? Run `gap-breaks-run`.
- **Equal totals.** They let a repeated total carry on the run. Ask: Is a total that stays the same still a rise? Run `equal-amounts`.
- **Members mixed.** They compare totals in one sequence for all members. Ask: What happens where one member's last day meets another member's first day? Run `two-members-adjacent`.
- **Payments, not days.** They compare each payment row with the one before it. Ask: What is the total for SD5 on 2 July, and how many payments make it? Run `same-day-payments`.

## Prerequisites

- Grouping rows and adding a column up for each group.
- Moving a date by one calendar day.
- Reading the previous row in a sorted order.
- Running counts over sorted rows.
