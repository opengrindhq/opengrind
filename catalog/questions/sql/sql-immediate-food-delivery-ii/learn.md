## Pattern

Working out a share over a group, where only one part of each group decides whether the group counts.

## Key insight

Decide the question per client, not per job. A client is immediate only when every job on its first booking day came back on the day it was booked. Later jobs cannot rescue it, and one late job on the first day rules it out.

## Questions that lead there

1. In the example, which jobs does client 1 have, and which of them fall on its first booking day?
2. For client 1, does the later job on 5 March change the answer? Should it?
3. Client 4 has two jobs on 8 March. How many of them decide whether client 4 is immediate?
4. If you count the jobs that came back the same day, how many does the example give? Is that the same as counting clients?
5. How would you find each client's earliest booking day, using only the table?
6. Once each client has a yes or a no, how do you turn the count of yes answers into a share of all clients?
7. For 2 immediate clients out of 4, what is the share to two decimals?

## Traps

- **Counting every job.** The question judges each client, not each job. Ask: "How many rows does your result count for client 4?" Let them run `later-only-immediate`.
- **Taking the lowest job number.** Job numbers may not follow booking dates. Ask: "Which job of client 1 was booked first, by date or by number?" Let them run `id-order-differs`.
- **Ignoring a tie on the first day.** Two jobs can share the earliest day. Ask: "Client 1 has two jobs on 1 April. Does the late one change anything?" Let them run `same-first-day-tie`.

## Prerequisites

- Grouping rows by a column and taking the earliest value in each group.
- Comparing two date columns for equality.
- Rounding a division to a fixed number of decimals.
- Joining a table back to a summary of itself.
