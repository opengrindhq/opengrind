## Pattern

Fewest steps when every step costs the same: breadth-first search. The genes are the nodes, and two genes are joined when they differ in one letter.

## Key insight

Try every gene one mutation out, then every gene two out, and so on. The first time the end gene is made, all the nearer genes have been tried, so no shorter way exists.

## Questions that lead there

1. Show `question`. Which of these bank genes can the start gene become in one mutation?
2. How many genes are one mutation from a given gene? How would you find the ones in the bank? Show `changes`, then step through it.
3. Suppose two of them are in the bank. Is it safe to move to the first one? Show `first-fit`, then step to the end.
4. What did that walk never look at? What order of trying genes would never miss a shorter way?
5. What could hold the genes that wait, so that the nearest comes out first? Show `outward`, then step through it.
6. In `outward`, two genes lead to TAAAAAAC. Why is it safe to skip it the second time?
7. What would happen if a gene could join the queue again and again?
8. How does the search show that the end gene can't be reached?

## Traps

- **Moving to the first gene that fits.** Ask: "What if another choice was shorter?" Let them run `greedy-trap`.
- **Requiring the start gene in the bank.** Ask: "Which genes does the statement say must be there?" Let them run `start-outside-bank`.
- **Accepting an end gene that isn't in the bank.** Ask: "Which check comes first, the bank or the end gene?" Let them run `end-not-in-bank`.
- **Counting a change of two letters as one mutation.** Let them run `two-letters-apart`.
- **Forgetting equal genes.** Ask how many mutations a gene needs to become itself. Let them run `same-start-and-end`.

## Prerequisites

- Strings and the places of their letters.
- A queue: join at the back, leave from the front.
- Sets for looking up a gene quickly.
