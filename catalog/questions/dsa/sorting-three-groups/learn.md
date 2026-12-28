## Pattern

One pass that keeps the longest list for each possible last number. Each new number extends the best list it may follow.

## Key insight

What a kept list can take next depends only on its last number. With three possible values, three lengths say everything about the numbers read so far.

## Questions that lead there

1. Show `question`. Which number would you delete here, and why that one?
2. Deleting the fewest is the same as keeping the most. What must the kept numbers look like, read in order?
3. How many ways are there to keep or delete each of 100 numbers?
4. Show `which-to-extend` with the two lists so far. Which list looks better?
5. Now a 2 arrives. Which list can take it? Show the rest. Which list won?
6. What do you need to know about a kept list to tell what it can take next?
7. If two lists both end in a 2, do you need to remember both? Which one can go?
8. So how many lengths do you need? Which lists can a 1 follow, and a 2, and a 3?
9. Show `three-lengths`, then step through it. Before each step, ask which row changes and which length it extends.
10. At the end, which of the three lengths gives the answer?

## Traps

- **Deleting every number smaller than the last one kept.** A large number near the front then blocks all the rest. Let them run `example-1`.
- **Letting a 2 forget the 1s before it.** Show the lost-ones picture and step through it. Let them run `restart-trap`.
- **Letting a 3 follow only 2s and 3s.** A 3 can come straight after a 1. Let them run `threes-after-ones`.
- **Using the length changed last.** The longest list may end in another value. Let them run `threes-run-first`.

## Prerequisites

- Reading a list once, from left to right.
- Taking the largest of two or three numbers.
