## Pattern

One pass from left to right, where each item's finishing time comes from the item before it.

## Key insight

A 1 gets home at the later of two times: one second for each 0 in front of it, or one second after the 1 ahead of it gets home.

## Questions that lead there

1. Show `question`. Which letters change in the first second, and why do all the swaps happen together?
2. How would you find the answer with no cleverness at all? Show `each-second`, then step through it.
3. What is the largest number of seconds a string of 1,000 letters can take? How many letters do you look at in all?
4. Follow just one 1. Which way does it move, and what must it pass?
5. Can one 1 ever pass another?
6. Show `follow-ones` at its start. The blue and the orange 1 each have one 0 in front of them. Will they get home in the same second? Step through it and check.
7. If the 1 ahead gets home at some second, what is the earliest the next one can be home?
8. So which two numbers do you need when you reach a 1? Show `home-times`, and before each step ask for the next column.
9. What about a 1 at the very start of the string?
10. Why is the time of the last 1 the answer?

## Traps

- **Forgetting that a 1 can wait.** They return the largest number of zeros in front of any 1. Ask what the string looks like after one second. Let them run `zeros-queue`.
- **Swapping the same 0 twice in one second.** The scan moves on by one letter after a swap, so it meets that 0 again. Ask which string the swaps are decided on. Let them run `zeros-pair`.
- **Counting 1s that never move.** Ask how long a 1 with no 0 in front of it takes. Let them run `ones-then-zeros`.
- **Only ever adding one second for the next 1.** Ask what happens when many zeros stand between two 1s. Let them run `example-3`.

## Prerequisites

- Reading a string once while keeping a few numbers.
- Taking the larger of two numbers.
