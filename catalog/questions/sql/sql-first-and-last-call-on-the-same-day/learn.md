## Pattern

Turning one row per call into one row per person, then comparing the earliest and latest entries in each person's group.

## Key insight

Each call belongs to both people, so every call must be seen from both ends. Within one person and one calendar day, the earliest and latest calls are the two ends, and that person qualifies when the other party is the same at both ends. A day with a single call matches itself.

## Questions that lead there

1. In the example, user 4 has three calls on 4 May. Who is on each one, and which came first?
2. Call 1 has user 1 as the caller. Should user 2, who was rung, get a row for it too? Why?
3. Pick user 1 on 4 May. Which calls involve user 1 that day, whether they dialled or were called?
4. Is the first call the one with the lowest call_id, or the one with the earliest placed_at? What goes wrong with the other choice?
5. Why does the calendar day matter? What happens to a user whose calls run past midnight?
6. If a user had only one call on a day, what would their first call and their last call be?
7. Once every call is seen from both ends, how would you pick the two ends of each user's day? What is still left to do before you return the list?

## Traps

- **Only the dialling side.** They look only at the caller column, so people who were only rung disappear. Ask: "User 5 never dialled anyone. Which rows show that user taking any call?" Run `caller-only-view`.
- **Dropping single-call days.** They require two calls, or they compare the first call with some other call. Ask: "On a day with one call, what is the first call and what is the last?" Run `single-call-day`.
- **Ordering by id.** They use call_id as the time order. Ask: "Are the rows inserted in the order the calls happened?" Run `time-not-id-order`.
- **Comparing across days.** They take the first and last call over the whole history. Ask: "Does the first call of the whole table fall on the same day as the last?" Run `different-days`.

## Prerequisites

- Stacking two columns of one table into a single list.
- Extracting the calendar date from a text timestamp.
- Picking the earliest and latest row within a group.
- Removing duplicate rows with DISTINCT.
