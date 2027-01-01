## Pattern

A sliding window that may hold one repeat. It takes in one digit on the right each time, and remembers where its last repeat is.

## Key insight

When a second repeat joins, only the older one has to go. Dropping its first digit breaks it, so the window can start at its second digit. An earlier start holds both repeats however far it runs, so the start only moves forward.

## Questions that lead there

1. Show `question`. Where are the repeats in this string? How many are there in the three 7s?
2. How would you find the answer by checking every piece? Show `every-window`, then step through it. What does each row of the grid hold?
3. Look at the crossed-out cells. Once a piece holds two repeats, why does every longer piece from that start fail too?
4. Compare two rows next to each other. Which repeats does the second start count again?
5. A second repeat joins the window. Which of the two repeats has to go?
6. What is the least you can drop to break that repeat? So where does the window start now?
7. What one thing must you remember to jump there straight away?
8. Show `last-repeat`, then step through it. Why is every piece in a column settled by one step?
9. Stop at the last step. The two repeats share a digit. Does the same jump still work?
10. Show `restart`, then step to the jump. Which digit could have stayed?

## Traps

- **Beginning again at the new repeat.** Ask: "Could the best piece begin before the new pair?" Show the picture of it, then let them run `slip-trap`.
- **Dropping both digits of the older repeat.** Ask: "Is one digit alone a repeat?" Let them run `paired-digits-large`.
- **Counting three equal digits as one repeat.** Ask: "How many digits in 777 equal the one right before them?" Let them run `example-2`.
- **Starting the best length at 0.** With one digit the loop never runs. Let them run `example-3`.

## Prerequisites

- Strings indexed by position.
- Comparing each item with the one before it in a single pass.
