## Pattern

A share where the same thing can fill many rows: reduce each table to the things being counted, match the two lists, then divide with a test for an empty list.

## Key insight

Count pairs, not rows. The requested pairs, each once, are the number to divide by. The accepted pairs are the requested ones that also appear in the acceptances, so the two lists must be matched, not only counted. With no requests there is nothing to divide by, so that case returns 0.

## Questions that lead there

1. Look at the five requests. Which rows name the same sender and receiver? (picture: meet)
2. If we divide the acceptance rows by the request rows, how many times does the pair 10 to 20 count on top, and how many times below? (picture: count-rows)
3. How would you turn the five request rows into a list that holds each pair once? How long is the list? (picture: to-pairs)
4. Both lists now have three pairs. Would you call the rate 1? Which requested pair has no answer? (picture: match-pairs)
5. Rider 10 asked rider 30, and there is an acceptance with rider 30 as the sender. Does it answer that request? (picture: match-pairs)
6. How do you keep only the pairs that are in both lists, and which columns must agree? (picture: match-pairs)
7. Two accepted, three requested: what does the database give when both numbers are whole, and how do you keep the fraction? (picture: divide)
8. Nobody asked anyone. What does the division give, and what should the answer be? (picture: nobody-asked)
9. If each requested pair held a 1 for accepted and a 0 for not, what would the average of those flags be? And with no requested pairs at all? (picture: flags)

## Traps

- **Counting rows, not pairs.** The rate moves each time someone asks again. Ask: "How many rows does the pair 10 to 20 take up in the requests?" Let them run `duplicate-requests`.
- **Removing repeats from the requests only.** A pair accepted twice adds two to the top. Ask: "If a pair was accepted twice, how many accepted pairs is that?" Let them run `duplicate-acceptances`.
- **Dividing the sizes of the two lists.** An acceptance nobody requested still counts on top. Ask: "Which request does each accepted pair answer?" Let them run `orphan-acceptance`.
- **Ignoring the direction.** A request one way is matched with an acceptance the other way. Ask: "Who is the sender in each of the two rows?" Let them run `mixed-pairs`.
- **Whole-number division.** Any rate below one comes out as 0. Ask: "What is one divided by three when both are whole numbers?" Let them run `duplicate-acceptances`.
- **No test for zero.** With no requests the query returns a NULL. Ask: "What does your query return when the number you divide by is zero?" Let them run `no-requests`.

## Prerequisites

- Counting rows, and listing each different value once.
- Matching rows of two tables on two columns at the same time.
- Dividing one count by another and rounding the result.
- NULL: what a division by zero gives, and what a row with no match shows.
