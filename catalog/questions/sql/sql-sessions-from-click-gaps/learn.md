## Pattern

Splitting one person's timed events into groups, where a long enough quiet gap starts a new group.

## Key insight

Each click is compared with the click just before it, for the same person. Only that gap decides whether a new session starts. The first click always starts one.

## Questions that lead there

1. Take Ada's three clicks in the example. Which neighbouring pairs are less than thirty minutes apart?
2. For each click, which click came right before it for the same person?
3. How would you reach that earlier click from the row itself?
4. What should happen to a person's first click, which has no click before it?
5. How many minutes lie between Bo's second and third clicks, and does that start a new session?
6. Once each click is marked as starting a session or not, how do you get one count per person?
7. Two clicks share a timestamp. What gap lies between them, and what does that do to the count?

## Traps

- **Forgetting the first session.** The first click of each person is not counted, so a person with one click gets nothing or zero. Ask: "What does your count say for a person with only one click?" Run `single-click-user`.
- **Treating the boundary as a new session.** A gap of exactly thirty minutes starts a session when it should not. Ask: "Is a click exactly thirty minutes after the last one still in the same session?" Run `exact-thirty-gap`.
- **Comparing only the time of day.** Times are compared without their dates, so a gap across midnight comes out wrong. Ask: "How many minutes lie between 23:40 on one day and 00:20 on the next?" Run `across-midnight`.

## Prerequisites

- Sorting rows within each group by a time column.
- Reading a text timestamp as a date and time, and measuring the gap between two of them.
- Adding up marks of 0 and 1 for each group.
