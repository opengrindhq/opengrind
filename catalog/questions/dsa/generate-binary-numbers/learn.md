## Pattern

Grow values from a smaller one, and use a queue to visit them in increasing order.

## Key insight

Adding a 0 to the end of a binary number x gives 2x, and adding a 1 gives 2x + 1. Start from 1 and take numbers from the front of a queue, putting these two children at the back. Smaller numbers have smaller children, so the queue stays in increasing order. A plain loop that converts each integer costs the same time and less space.

## Questions that lead there

1. Show `question`. What decides the order: the integer, or the text of its binary form?
2. What is the simplest way to build this list? Which part of it takes the time?
3. How would you write 10 in binary by hand? Show `halving`. Why do we read the remainders from bottom to top?
4. Take the binary number 11. What does it become with a 0 on the end? With a 1?
5. Start from 1 and keep doing that. How many ways are there to reach a given number?
6. You have 10 and 11 waiting. You take 10 and get 100 and 101. Where must they go so that 11 comes next? Show `grow`, then step through it.
7. The front number is over n. Can anything behind it still belong in the list?
8. What if you followed one branch to its end first? Show `branch-first`, then step through it.
9. Which of the two ways would you hand in here, and why?

## Traps

- **Sorting the text.** Ask which is bigger, 100 or 11, and which comes first as text. Let them run `lexicographic-trap`.
- **Finishing one branch first.** Ask what comes right after 100 in their list. Let them run `branching-trap`.
- **Never stopping.** Every number taken adds two more, so the queue never empties by itself. Let them run `one`.
- **Stopping one early.** A loop that ends before n misses the last number. With n = 1 the list comes back empty. Let them run `one`.

## Prerequisites

- Binary digits, and halving a number to find them.
- A queue: new items join the back, and the next one leaves the front.
- A tree, where each box has children below it.
