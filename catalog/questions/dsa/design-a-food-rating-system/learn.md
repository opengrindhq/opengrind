## Pattern

One heap per group, with lazy deletion: leave an out-of-date entry where it is, and drop it when it reaches the front.

## Key insight

An out-of-date entry can give a wrong answer only from the front of the heap. So a change adds a new entry and never searches for the old one. A question checks the front entry against the food's rating now, and drops it until the two agree.

## Questions that lead there

1. Show `question`. Which foods can be the answer to `highest_rated("asian")`? Does paella matter?
2. What is the simplest way to answer correctly after any change? Show `scan`, then step through it.
3. What does a change cost there? What does a question cost, when one cuisine has thousands of foods?
4. A question returns one name. What could each cuisine keep so that its best food is always in front?
5. Now tofu's rating changes. Where is its old entry in the heap, and what would it cost to find?
6. Suppose we leave the old entry and add a new one. What could go wrong? Show `trusted-front` and step to the first wrong answer.
7. When does an old entry do harm? How could you tell that the front one is old? Show `front-check`, then step through it.
8. Can dropping an entry ever lose a food?
9. Show `whole-test`. How many entries can be dropped in all, over every question?

## Traps

- **Trusting the front.** A food whose rating fell still has its old, higher entry. Let them run `stale-top`.
- **Dropping only one entry.** Two old entries can wait in front of the answer. Let them run `example-3`.
- **Changing the rating without adding an entry.** The food's old entry gets dropped, and the food is gone. Let them run `example-1`.
- **Letting the first arrival win a tie.** The smaller name wins, whenever it was added. Let them run `all-equal-tie`.
- **Letting the larger name win a tie.** It happens when entries are plain (rating, name) pairs and the code takes the largest pair. Let them run `short-name-prefix`.

## Prerequisites

- Looking up a value by its key in a hash map.
- What a heap offers: the best item in front, and O(log n) to add an item or remove the front one.
- Comparing two items by one field, and by a second field on a tie.
