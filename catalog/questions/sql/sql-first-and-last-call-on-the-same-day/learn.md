## Pattern

Compare the first and last row of each group, when each row of the table belongs to two people.

## Key insight

A call belongs to both users, so give it two rows, one from each end. Then make one list for each user and day, in time order. The first and last rows of a list are brought onto one row and compared. A day with a single call matches itself.

## Questions that lead there

1. Look at user 11's calls on the first day. Who was on the first one, who was on the last, and does the call in between matter? (picture: call-log)
2. User 12 never dialled anyone. If you read only the caller's column, what happens to user 12? What happens to user 14, who dialled once and was rung once? (picture: both-ends)
3. How could one call give a row to each of its two users? (picture: both-ends)
4. Take all of user 11's calls as one list. Who is first and who is last? What changes when each day has a list of its own? (picture: day-by-day)
5. Which column puts a day's calls in order? Look at the times of calls 1 and 2 before you answer. (picture: call-log)
6. If you count a day's calls from the earliest, the first call is easy to spot. How could a second count make the last call just as easy? What does a day with one call get? (picture: both-counts)
7. The two people to compare are on different rows. How can they end up on the same row? (picture: pick-ends)
8. Whose day fails the comparison, and why? (picture: compare)
9. Users 11 and 13 pass on two days each. What is left to do? What would go wrong if you asked for at least two calls a day? (picture: once-each)

## Traps

- **Only the caller's end.** They read only the caller's column, so a user who only took calls has no rows. Ask: "User 5 never dialled anyone. Which of your rows show user 5's calls?" Run `caller-only-view`.
- **One list for the whole log.** They compare a user's first and last call ever, and lose a user who matches on one day. Ask: "What date is the first call on, and what date is the last?" Run `different-days`.
- **Ordering by id.** They take the lowest `call_id` as the first call. Ask: "Which column says when a call happened?" Run `time-not-id-order`.
- **Refusing one-call days.** They ask for two different calls. Ask: "On a day with one call, which call is the first and which is the last?" Run `single-call-day`.
- **A window that stops too soon.** They read the last value with the default frame, so every row sees itself as the last. Ask: "On the first row of the day, how far ahead can `LAST_VALUE` see?" Run `no-qualifiers`. (picture: whole-frame)

## Prerequisites

- Stacking the rows of two queries into one list.
- Taking the date from a date and time.
- Grouping rows, and what MAX does with NULL.
- What a window function is, at least in outline.
