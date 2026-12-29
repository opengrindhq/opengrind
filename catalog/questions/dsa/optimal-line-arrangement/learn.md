## Pattern

Dynamic programming over prefixes, sped up with two monotonic deques: one for the starts that make a snug last row, one for the starts that make a loose one.

## Key insight

As a row grows, its start turns from loose to snug to too wide, and never back. So the snug starts and the loose starts are two stretches that only slide right. In each stretch only the highest saved score matters. A start can go from its stretch once a later start there scores at least as well.

## Questions that lead there

1. Show `question`. How wide is a row with the first two words, and how much room does it leave?
2. Does a completely full row score more than one that leaves exactly `m`? Show `fill-up`, then step through it. What did the full first row cost us?
3. Look only at the last row. If you know the word it starts at, what do you still need to know about the words before it?
4. Show `last-row`, then step through it. Why does box 2 change from -2 to 1?
5. When a row is already too wide, why can you stop trying earlier starts?
6. With 100,000 one-letter words and rows of 10,000, how many starts do you try for each last word?
7. Fix one start and keep adding words. How does the row's score change, and can it ever change back?
8. Show `turning`, then step through it. For one last word, where are the snug starts, and where are the loose ones?
9. In the green stretch, every row adds the same point. Which start would you pick?
10. Two starts are both loose, and the later one's box is at least as high. When could the earlier one still be the better loose start?
11. Show `two-lines`, then step through it. Start 3 is dropped from the loose line. Why does it still give the answer?
12. How many times can one start join a line, and how many times can it leave?

## Traps

- **Filling every row.** Ask: "What does a full row earn that a nearly full one doesn't?" Let them run `greedy-trap`.
- **A blank for every word.** Ask: "How many gaps are there between two words?" Let them run `all-equal`.
- **Leaving exactly m.** Ask: "Does a row that leaves exactly the limit gain or lose?" Let them run `example-1`.
- **Moving only the survivors.** They hand a start to the snug line only if it is still in the loose line. Ask: "It lost to a later loose start. Which of the two turns snug first?" Let them run `example-4`.
- **A start that is too wide.** Ask: "Does the front of the snug line still fit?" Let them run `rising`. If they drop only one start where two have to go, let them run `two-long-gaps`.
- **No snug row at all.** Ask: "What if every row that fits leaves too much room?" Let them run `threshold-zero`.

## Prerequisites

- Dynamic programming over a single list.
- Running totals, to get the length of a stretch of words in one step.
- A deque, a list that adds and removes at both ends.
