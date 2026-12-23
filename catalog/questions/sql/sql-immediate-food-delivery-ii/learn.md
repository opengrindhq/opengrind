## Pattern

A percentage of groups, where only the earliest rows of each group decide whether it counts, and several rows can tie for earliest.

## Key insight

The rows are jobs, but the answer is about clients. Find each client's earliest booking day, keep every job booked on that day, and turn those jobs into one 1 or 0 for the client: 1 only when all of them came back the day they were booked. Then divide clients by clients.

## Questions that lead there

1. Which of client 1's jobs decides whether client 1 is immediate, and which one does not matter? (picture: meet)
2. Suppose we count every client with at least one job on time. Which clients get counted, and which of them should not? (picture: any-on-time)
3. How do you get one earliest day for each client out of these rows? (picture: first-day)
4. Now you have the day but not the jobs. What has to match to bring back only the jobs booked on that day? (picture: keep-first)
5. Could you take the lowest job number instead of the earliest day? What would have to be true of the numbers? (picture: lowest-number)
6. Client 4 has two jobs left. One is on time and one is late. How do you turn two flags into one answer, and why does one late job settle it? (picture: all-of-them)
7. What does one row stand for when you divide? How many times does client 4 count if you divide the jobs? (picture: votes)
8. One client of three is immediate. What does the database give if you multiply by a whole hundred, and what should it give? What if there are no jobs at all? (picture: division)
9. Can you say "every first-day job was on time" with the word "no" instead of "every"? How would you search for that? (picture: search)

## Traps

- **Counting any job on time.** A later job that came back the same day makes the client count. Ask: "Which booking does the question ask about?" Let them run `later-only-immediate`.
- **Taking the lowest job number.** Job numbers may not follow booking dates. Ask: "How do you know which job was booked first?" Let them run `id-order-differs`.
- **Checking one job of a tie.** Two jobs can share the first day, and one job alone cannot decide the client. Ask: "Client 1 has two jobs on that day. Which one did you look at?" Let them run `same-first-day-tie`.
- **Dividing jobs instead of clients.** A client with two first-day jobs counts twice. Ask: "What does one row stand for when you divide?" Let them run `same-first-day-tie`.

## Prerequisites

- Grouping rows by a column and taking the earliest value in each group.
- Joining a table back to a summary of itself.
- Turning a test into 1 or 0 with a CASE, and adding the results.
- Rounding a division to a fixed number of decimals.
