## Pattern

A greedy choice that holds numbers on a stack until it is safe to write them.

## Key insight

A number followed by a fall can't be written until enough smaller numbers are held for the falls after it. So hold the numbers 1 to n on a pile, in order. A rise, or the end of the pattern, ends the run of falls. Then the pile is emptied from the top, and the numbers come off falling. Each position gets the smallest number that still leaves enough smaller ones for the falls after it.

## Questions that lead there

1. Show `question`. What does each letter say about two neighbouring numbers?
2. If every letter were a rise, what would the smallest answer be?
3. For the pattern `DDI`, can the answer start with 1? With 2?
4. While the letters are falls, what could you do with a number instead of writing it?
5. Which held number has to be written first? Show `front-list`, then step through it.
6. What do the teal numbers cost when the pattern is 100,000 falls?
7. How could you keep the held numbers so that none of them ever moves? Show `pile`, then step through it.
8. When may the pile be emptied? Which two things end a run of falls?
9. Why could no position hold a smaller number? Show `runs`, and stop at the last step.
10. What goes wrong if the oldest held number is written first? Show `same-order`, then step through it.
11. How many numbers does a run of two falls touch? Show `one-short`, then step through it.

## Traps

- **Writing the run in the order it came.** Ask: "In a run of falls, which held number must be written first?" Let them run `down-then-up`.
- **Turning a run round one number short.** Ask: "How many numbers does one fall touch?" Let them run `one-down`.
- **Forgetting the last run.** Ask: "What happens to the numbers still held when the pattern ends?" Let them run `up-then-down`.

## Prerequisites

- Reading a string one position at a time.
- A list used as a stack: adding and taking off at the end.
- Comparing two lists from the left.
