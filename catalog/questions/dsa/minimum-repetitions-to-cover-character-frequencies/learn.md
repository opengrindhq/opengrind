## Pattern

Binary search on the answer: try a number of copies, check whether it is enough, and rule out every number on one side of it.

## Key insight

For a fixed number of copies, the shortest block needs each letter's count divided by the copies, rounded up. More copies never make that block longer. So the numbers split once, into too few and enough.

## Questions that lead there

1. Show `question`. Does the order of the letters matter, or only how many there are of each?
2. Suppose you must use two copies, both the same. The string has seven of the letter a. How many must one copy hold?
3. Show `one-count`, then step through it. Why can't the spare letters be left out?
4. So how do you check one number of copies?
5. With no cleverness at all, how would you find the smallest one that works? Show `try-each`, then step through it.
6. How many tries could that take for 100,000 equal letters and a limit of one?
7. Add one more copy. Can any letter need more places in the block than before?
8. What does that say about the block's length for every number of copies? Show `one-block`, one stage at a time.
9. You try one number and it is enough. Which numbers are settled? What if it is too few?
10. What is the smallest number worth trying, and the largest? Why does the largest always work?
11. Which number should you try first? Show `halve-copies`, then step through it.
12. When the middle number works, why does `hi` move onto it and not below it?

## Traps

- **Rounding the share down.** Ask: "Three a's over two copies. Does one a in each copy cover them?" Let them run `three-same-tight`. Rounding down returns 2 there, not 3.
- **Dividing the whole length by the limit.** Eight letters in blocks of four looks like two copies. Ask how many of the five a's a copy would need, and what room is left. Let them run `example-1`, where this returns 2 and the answer is 3.
- **Starting the top of the range at the block limit.** Ask whether the answer can be larger than the limit. Let them run `three-same-tight`. The limit is 1 there, so the search ends at once with 1.
- **Moving hi below a middle that works.** Ask what happens if the middle was the answer. Let them run `example-1`, where the first try, 3, is the answer. This version returns 2.

## Prerequisites

- Counting how often each letter appears.
- Integer division, and rounding up with it.
- Binary search on a sorted list.
