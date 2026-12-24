## Pattern

Keep a table of counts as numbers arrive, so that a find asks one question for each number and never tries pairs.

## Key insight

Once you hold one number, only one other number can complete the pair: the value minus it. A table of counts says at once whether that partner is stored. When the partner is the number itself, it takes two copies.

## Questions that lead there

1. Show `question`. What does one find have to decide?
2. How would you answer a find with no cleverness at all? Show `every-pair`, then step through it.
3. Look at the second grid. Which of those sums had the first find already worked out?
4. How many pairs is that when 9,000 numbers are stored?
5. Take the stored number 4 and the value 7. Which numbers could complete that pair?
6. What would you have to keep to know at once whether that number is stored?
7. Show `ask-partner`, then step through the first find. Why can the whole row for 4 go after one question?
8. In the second find, 4 needs a 4. Is there a pair?
9. What changes when a second copy arrives? Show `second-copy`, then step through it.

## Traps

- **Pairing an entry with itself.** Ask: "Can a single 5 make 10?" Let them run `edge-self-not-pair`.
- **Losing repeats.** Ask: "If 0 is added twice, how many entries are there?" Let them run `edge-zero-pair`.
- **Keeping an old answer.** Remembering what a find returned goes wrong once another number is added. Let them run `edge-find-then-add`.

## Prerequisites

- Hash maps, and why a lookup takes about the same time at any size.
- A class that keeps data between calls.
