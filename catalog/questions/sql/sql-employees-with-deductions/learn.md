## Pattern

A total for each member of a list, where a member with nothing to add must still be counted as 0, and then a test on that total: round each row, group and add, attach the totals to the full list, compare.

## Key insight

The bakers table decides who can appear, because the shift table never mentions a baker with no shifts. Round each shift up before adding, since rounding once at the end loses part minutes. Give a missing total the value 0 before the test, then keep only totals strictly below the required minutes.

## Questions that lead there

1. Amy and Kim have two shifts each. What do the tables hold for Joe, and does Joe belong on the list? (picture: meet)
2. How do you get the length of one shift from two pieces of text? (picture: ceiling)
3. A shift of 1770 seconds is 29 minutes and 30 seconds. What does dividing by 60 give here, and what should it give? (picture: ceiling)
4. What could you add before dividing, so that any leftover reaches the next minute but an exact shift stays the same? (picture: ceiling)
5. How do Amy's two rows become one number? (picture: totals)
6. If you add Amy's seconds first and round once, what do you get, and would Amy be on the list? (picture: totals)
7. You have a total for Amy and a total for Kim. When you match them to the bakers, who has no match, and what should happen to that baker? (picture: keep)
8. Kim has 66 minutes and must work 2 hours. What has to change before you compare those two numbers? (picture: zero)
9. Joe's total is NULL. What does a comparison with NULL give, and does the row stay? How do you fix that? (picture: zero)
10. Amy worked 60 minutes and owes 60. Which comparison leaves Amy out? (picture: strict)
11. Two bakers are called Pia. What goes wrong if you group by name? (picture: same-name)

## Traps

- **Dropping bakers with no shifts.** They match the bakers to the totals the plain way, so a baker with no total is lost. Ask: "Ivy has no shifts. What does your result show for Ivy?" Let them run `nobody-clocked-in`.
- **A 0 that comes too late.** They keep every baker and show 0 in the output, but the test still reads the missing total. Ask: "What value does your comparison see for Lou?" Let them run `nobody-clocked-in`.
- **Rounding once at the end.** They add the raw seconds and round the total. Ask: "What does a 30 second shift count as on its own, and what do two of them count as?" Let them run `partial-minute`.
- **Minutes against hours.** They compare the total with `required_hours` as it is stored, so bakers who are short look far above it. Ask: "Cal worked 119 minutes and must work 2 hours. Which unit is each number in?" Let them run `exact-required`.
- **Keeping the exact match.** They return a baker who worked exactly the required time. Ask: "Ada worked every minute Ada owed. Is Ada short?" Let them run `exact-required`.
- **Grouping by name.** Two bakers with one name share a total. Ask: "What tells the two Pias apart in the shift table?" Let them run `same-name-bakers`.

## Prerequisites

- Grouping rows and adding up a column within each group.
- Matching rows from one table to another by a shared id, and what a join does with a row that has no match.
- NULL: a comparison with it is never true.
- Dividing whole numbers, which drops the remainder.
- Turning a time stored as text into a number of seconds.
