## Pattern

Pairing rows that belong to the same person, then keeping the pairs whose dates sit close together.

## Key insight

Two tickets form a match when they are at most seven days apart. A ticket must never be paired with itself, and zero days apart still counts. Once a rider has one matching pair, list that rider once.

## Questions that lead there

1. Take Ada in the example. Which two tickets would you compare, and how many days lie between them?
2. Bo has two tickets. How many days apart are they, and would a limit of seven days keep Bo?
3. Ed also has two tickets. Would the same limit keep Ed, and what does that tell you about the limit?
4. Cy has one ticket. What happens if a ticket is compared with itself, and how would you stop it?
5. Suppose two of Di's tickets were bought on the same day. Is zero days within seven days?
6. If Di had three tickets, how many pairs would you have to check, and how often should Di appear in the answer?
7. Which riders belong in the answer for the example, and what gap puts each of them there?

## Traps

- **Counting the boundary wrong.** They keep only gaps under seven days, so a gap of exactly seven drops out. Ask: Is a gap of exactly seven days within seven days? Run `exact-seven-days`.
- **Going one day over.** They allow gaps up to eight days. Ask: Gus's two tickets are eight days apart. Is eight within seven? Run `eight-days`.
- **Dropping same-day pairs.** They require the first ticket to be strictly earlier than the second. Ask: What does your test say for two tickets bought on the same day? Run `same-day-pair`.

## Prerequisites

- Comparing dates stored as text.
- Joining a table to itself on a shared column.
- Counting the days between two dates.
- Removing repeated rows with DISTINCT.
