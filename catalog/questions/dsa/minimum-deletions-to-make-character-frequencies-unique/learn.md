## Pattern

Greedy on the counts: finish them one by one, and drop each to the nearest free number.

## Key insight

Two equal counts can't both stay, so one must lose a character. They are alike, so it doesn't matter which. Every deletion made for that reason is forced, so the total is the fewest.

## Questions that lead there

1. Show `question`. Which letters break the rule, and what is one deletion that fixes it?
2. Does it matter where in the string a letter stands? What is the only thing we need to know about each letter?
3. Show `one-clash` at its start. Two piles are equally high. Can both stay as they are?
4. Which of the two should lose a square? What heights are left in each case?
5. Step through `one-clash`. Pile b leaves one clash. Where does it land?
6. Why can no other plan use fewer deletions?
7. After each deletion the code compares every pair again. If we finish the piles one at a time, what do we need to remember?
8. Show `free-height`, then step through it. How does a pile know when to stop dropping?
9. The last two piles both reach zero. Why is that allowed?
10. Would another order of the piles change the total?

## Traps

- **Lowering once.** Ask whether the new count can already belong to another letter. Show the picture of the pile that drops only once, then let them run `three-pairs`.
- **Counting zero as taken.** Ask what a letter with no copies left still blocks. Let them run `three-singles`.

## Prerequisites

- Counting how often each item appears.
- Sorting a short list.
- A set, to check whether a value is already used.
