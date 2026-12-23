## Pattern

Split a person's events into groups at the long gaps: compare each row with the row before it, mark the rows that start a group, and add up the marks.

## Key insight

A session has exactly one first click, so counting the clicks that start a session counts the sessions. A click starts one in two cases: the person has no click before it, or the gap to that click is over the limit. The click before must belong to the same person and be the one before it in time.

## Questions that lead there

1. Look at Dara's clicks in time order (picture: clicks). How many sessions do you count by hand, and what did you compare each click with?
2. The two times to compare are on two rows. How can one row hold both, without losing any row? (picture: gaps)
3. Which clicks have nothing before them, and what does the row hold there? (picture: gaps)
4. The times are text. What do we need before a subtraction gives the gap, even across midnight? (picture: gaps)
5. In which two cases does a click start a session? (picture: starts)
6. Each start is marked 1 and every other click 0. How does that give one number for each person, and why is it the number of sessions? (picture: starts)
7. Suppose all the clicks stand in one line, whoever made them. What is Finn's click compared with, and what happens to Finn's count? (picture: wrong-before)
8. Now sort Dara's clicks by click_id. Which gap looks strange, and which long wait is lost? (picture: wrong-before)
9. Try a test for at least the limit, a test with no rule for the first click, and a gap that ignores the date. Who does each get wrong? (picture: wrong-tests)

## Traps

- **Forgetting the first click.** The candidate counts only the long gaps. Ask: "Kai clicked once. How many gaps are there, and how many sessions?" Let them run `single-click-user`.
- **Counting a gap of exactly thirty minutes.** The candidate tests for at least the limit. Ask: "Is thirty minutes more than thirty minutes?" Let them run `exact-thirty-gap`.
- **Cutting the gap to whole minutes.** The candidate divides the seconds by 60 before the test. Ask: "A gap is thirty minutes and one second. What is left after your division?" Let them run `one-second-over`.
- **Ignoring the date.** The candidate subtracts only the times of day. Ask: "Lu clicks at 23:40 and again at 00:20. What does your subtraction give?" Let them run `across-midnight`.
- **Looking back at someone else's click.** The candidate sorts everyone's clicks together. Ask: "Finn has one click. What does your query compare it with?" Let them run `three-visitors`.
- **Trusting the order of the ids.** The candidate sorts each person's clicks by click_id. Ask: "Which of Dara's clicks has the lowest id, and when was it?" Let them run `three-visitors`.

## Prerequisites

- Window functions, with `PARTITION BY` and `ORDER BY` inside `OVER`.
- Times stored as text, and turning one into a number of seconds.
- `CASE` to turn a test into 1 or 0.
- Adding up a column for each group with `GROUP BY` and `SUM`.
