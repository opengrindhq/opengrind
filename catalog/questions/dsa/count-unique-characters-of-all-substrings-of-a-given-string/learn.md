## Pattern

Stop counting substrings one by one. Count, for each letter occurrence, how many substrings it is the only copy in, and add those up.

## Key insight

A letter at some position is unique in a substring exactly when the substring starts after its previous copy and ends before its next copy. That is a product of two gaps. Summing the products over all positions gives the answer in one pass, using the last two positions of each letter.

## Questions that lead there

1. How many substrings does a string of 100,000 letters have? Can you visit each one?
2. Take a single letter. In how many substrings is it the only copy of that letter?
3. What decides the number of starting points for that substring, and what decides the number of ends?
4. A letter appears again later. How does that change the count for its first copy?
5. Can the running count from one position be reused for the next one?

## Traps

- **Ignoring the later copy.** Ask what a substring that runs past a second copy of the same letter does. Let them run `letter-returns`.
- **Only counting letters that are unique in the whole string.** Ask whether a letter can be unique inside a smaller piece. Let them run `no-singletons`.
- **Off by one at the start.** Ask what the previous position is for a letter that has not appeared yet. Let them run `single-letter`.

## Prerequisites

- Counting substrings and why there are about n squared of them.
- Keeping a running total while sweeping a string once.
- Multiplying counts of choices for independent ends.
