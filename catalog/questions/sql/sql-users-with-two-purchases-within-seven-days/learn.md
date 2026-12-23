## Pattern

Compare two rows of the same table: join the table to itself, then test the gap between the two rows.

## Key insight

A pair is two different tickets of one rider. The self-join puts both days on one row, and the ticket ids keep a ticket from meeting itself. The gap has no direction, so its sign must go before the limit is tested. Zero and seven are both inside the limit.

## Questions that lead there

1. Look at the tickets (picture: tickets). Which rider can you rule out without looking at any date, and why?
2. The two days to compare are on two rows. How can one query put both on the same row? (picture: meet-itself)
3. We match the table to itself on the rider alone. What does a rider with one ticket join to, and how many days apart are those two? (picture: meet-itself)
4. Which column tells two different tickets apart, even when the rider and the day are the same? (picture: meet-itself)
5. The days are text. What do we need before a subtraction can count days? (picture: days-between)
6. Each pair is there both ways round. What does the subtraction give for Uma each way, and which of the two would pass the limit? (picture: days-between)
7. After the limit, how many rows does each kept rider have? What makes that one? (picture: cut)
8. Try a limit that stops just under seven, one that goes up to eight, and a test for a strictly earlier ticket. Which rider does each get wrong? (picture: limits)
9. Now sort each rider's tickets by day, and put the day of the ticket before on each row. Which rows have nothing before them? (picture: neighbours)
10. Take a pair with other tickets between them. How does its gap compare with the gaps inside it, and why is checking neighbours enough? (picture: skipped)

## Traps

- **A ticket meeting itself.** The candidate joins on the rider alone. Ask: "Max has one ticket. Which rows does it join to?" Let them run `single-purchase`.
- **A gap with a sign.** The candidate subtracts one day from the other and tests the result as it is. Ask: "Gus's tickets are eight days apart. What does your subtraction give when the later ticket comes first?" Let them run `eight-days`.
- **Leaving out exactly seven.** The candidate keeps only gaps under seven days. Ask: "Is a gap of exactly seven days at most seven?" Let them run `exact-seven-days`.
- **Going one day over.** The candidate lets gaps of eight days in. Ask: "Is eight days within seven?" Let them run `eight-days`.
- **Losing the same day.** The candidate asks for a strictly earlier ticket, to stop a ticket meeting itself. Ask: "Jo bought two tickets on one day. Which of them is earlier?" Let them run `same-day-pair`.

## Prerequisites

- Joining two tables on a shared column.
- Giving a table a short name with `AS`.
- Dates stored as text, and counting the days between two of them.
- Removing repeated rows with `DISTINCT`.
