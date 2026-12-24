## Pattern

Dynamic programming over a word and a position: one cost for each letter still to spell and each place the pointer can be. Fill it from the end of the word, so the rest is always known.

## Key insight

The cost of the rest of the word depends only on which letter comes next and which position is under the pointer, not on how you got there. So work it out once for each pair. Each cost is the cheapest choice of turns, plus one press, plus the rest from where you land.

## Questions that lead there

1. Show `question`. How many turns to the c? Which way would you go to reach the e?
2. What if a letter sits at two positions? Which one would you take?
3. Show `nearest`, then step through it. What did the nearer t cost at the next letter?
4. So what must you know about a position, besides how far it is?
5. How would you find the best way with no cleverness at all? Show `every-choice`, then step through it.
6. Look at the two orange boxes. What question does each one ask? Can their answers differ?
7. So which two facts decide the cost of the rest of the word?
8. Which row of costs could you fill in with no work at all?
9. Show `costs`, then step through the row for the last letter. Where does each cell get its rest from?
10. Step through the other rows. Why does a cell compare both x's and not just the nearer one?
11. Which cell is the answer, and why that one?
12. How many cells are there for 100 letters on the dial and 100 in the word? How much work is each?

## Traps

- **Taking the nearest copy.** Ask: "Where does that leave you for the next letter?" Let them run `example-4`, or `greedy-trap` where both copies are equally near.
- **Turning one way only.** Ask: "What is next to the first letter on the other side?" Let them run `one-way-trap`.
- **Skipping the press.** Ask: "The letter is already on top. Is it spelled yet?" Let them run `all-same`.
- **Writing new costs over the old row.** Ask: "Which row should this cell read, and is it still there?" Let them run `example-1`.

## Prerequisites

- Distance on a circle: the smaller of going forward and going back.
- Recursion that tries every choice and keeps the smallest result.
- Filling a table one row at a time, where each row reads the one before it.
