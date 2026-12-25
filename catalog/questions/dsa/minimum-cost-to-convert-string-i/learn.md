## Pattern

Shortest paths between every pair of a few points, worked out once, then one lookup for each position.

## Key insight

A position's price depends only on the letter it holds and the letter it needs. There are just 26 letters, so one table of the cheapest chain for every pair answers every position. Letting each letter take a turn as a stop fills that table, one sum at a time.

## Questions that lead there

1. Show `question`. What must the first position turn into, and what are the ways to get there?
2. Does the price of one position depend on what happens at another?
3. How would you find the cheapest way for one position? Show `every-search`, then step through it.
4. Compare the first and last rows. What did the last search find that we didn't already have?
5. A string can have 100,000 positions. How many different starting letters can there be?
6. So what could we work out once, before looking at the strings?
7. Say the table knows the cheapest way from a to b, and from b to c. What does it cost to go from a to c through b?
8. If every letter gets a turn as that stop, what do we check for each pair on its turn? Show `turns`, then step through it.
9. On the turn of c, a reaches c for 5. Which stop is hidden inside that 5, and why don't we need to know?
10. How do we get the answer from the finished table? Show `add-up`, then step through it.
11. What do we return if one of those cells is still ∞?

## Traps

- **Using only direct changes.** Ask: "No change goes from a to c. Is there still a way to get there?" Let them run `chain-three`.
- **Reading the changes backwards.** Ask which letter the change starts from. Let them run `reversed-only`.
- **Skipping a position that can't be fixed.** Ask what the whole string becomes if one letter stays wrong. Let them run `skip-unreachable`.
- **Keeping the last cost listed for a pair.** Ask what happens when the same change is listed again and costs more. Let them run `random-medium`.
- **Trying every stop for one pair before moving to the next pair.** Ask whether the parts of the chain are known yet. Let them run `random-medium`.

## Prerequisites

- Shortest paths on a small graph with one-way, priced edges.
- Reading and writing a two-dimensional table, with letters turned into positions.
