## Pattern

Scan a string once, grouping equal neighbours into runs, with a rule that limits how long a run can be.

## Key insight

The cap turns one long run into several chunks. A single scan with an index and a counter handles all of them, because each chunk depends only on the letter where it starts and the cap.

## Questions that lead there

1. Where does a chunk start, and what decides where it stops?
2. What is the largest count a chunk can record?
3. What should happen to a run of twenty letters?
4. Can you decide each chunk without looking at anything before it?
5. How do you make sure the last run of the word is written?
6. How many times is each letter read?

## Traps

- **Leaving out the cap.** Ask: "What does the statement say about a run longer than nine?" Let them run `ten-capped`.
- **An off-by-one at the cap.** Ask: "Is a run of exactly nine allowed as one chunk?" Let them run `nine-exact`.
- **The last run.** Ask: "What happens to the final letters once the scan reaches the end?" Let them run `abba`.

## Prerequisites

- Reading a string with an index.
- Counting equal neighbours in one pass.
