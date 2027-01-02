## Pattern

Count the letters, then ask how many copies of the most common one have nowhere new to go.

## Key insight

Only the most common letter can be forced to match. Each of its copies needs a place that held another letter, and the copies left over have none.

## Questions that lead there

1. Show `question`. Which positions changed here, and what are we trying to make large?
2. How would you find the answer with no cleverness at all? Show `every-order`, then step through it.
3. How many orders are there for 26 different letters?
4. Does it matter where in the string a letter sits, or only which letter each place had and which it gets?
5. So put equal letters side by side. How far must the row slide for a block to clear itself? After they answer, show `slide` at its start.
6. When can a letter still meet a copy of itself? Step through `slide` and watch places 2 and 3.
7. Can two different letters both be crowded like that? Why not?
8. Take the most common letter. Which places can its copies go to and make a change? Show `crowded`, then step through it.
9. What if there are more places than copies? Show `roomy`, then step through it.
10. So what do you have to compute, and do you still need to sort?

## Traps

- **Answering with the length.** Ask whether ten m's can all leave their places when there is one q. Let them run `dominant-letter-trap`.
- **Forgetting the zero.** With more places than copies, top minus others is below zero and the answer grows past the length. Let them run `example-1`.
- **Counting each other letter once.** A place that takes an a changes, and so does the place its old letter goes to. Let them run `example-2`.
- **Just reversing the string.** The middle letter of abcde stays where it is. Let them run `example-1`.

## Prerequisites

- Counting how often each letter appears.
- Saying why no arrangement can beat a number, and then showing one that reaches it.
