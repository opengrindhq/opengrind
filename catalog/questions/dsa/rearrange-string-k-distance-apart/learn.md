## Pattern

Greedy choice with a waiting time: at each place, take the allowed letter with the most copies left.

## Key insight

The letter with the most copies left needs the most room, so it goes first whenever it is allowed. A letter just placed waits until k - 1 others have gone in. If this rule gets stuck, no arrangement exists.

## Questions that lead there

1. Show `question`. After you place a letter, which places can the same letter not take?
2. Which rule would you try first for choosing the next letter? Show `early-letters`, then step through it. What do the grey cells mean?
3. That rule got stuck. Which pile was left at the end, and when should it have started?
4. So which white letter should go in at each place? Show `most-left`, then step through it.
5. Why does `b` go in at place 3, and not at place 1 or 2?
6. How would the code know which letter is allowed again? How many letters are waiting at once?
7. How would it find the letter with the most copies left without reading the whole string again?
8. Can every string be arranged? Show `stuck`, then step through it. Where would the third `a` have to go?
9. If our rule is stuck, could another order still have worked? Swap two names in that other order and see.

## Traps

- **Taking the first letter allowed.** Ask which pile is still waiting at the end. Let them run `trap-early-letters`.
- **Only keeping neighbors apart.** Ask what the distance means for a letter two places later. Let them run `trap-tight-letters`.
- **Rounding the limit down.** Ask how many copies of one letter fit in five places when equal letters are 2 apart. Let them run `trap-ceiling-slots`.
- **Waiting one place too long.** Ask how many other letters go in between two equal letters at distance 3. Let them run `example-1`.
- **Returning the unfinished string.** Ask what to return when copies are left but none is allowed. Let them run `example-2`.

## Prerequisites

- Counting letters.
- A max-heap, which hands over the largest item, and a queue, which hands over the oldest.
- What a greedy choice is: take the best-looking option now and never go back.
