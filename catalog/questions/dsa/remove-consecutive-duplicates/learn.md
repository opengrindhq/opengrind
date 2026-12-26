## Pattern

Settle each letter by comparing it with its neighbour. A recursive call settles one letter and hands on the next position.

## Key insight

In a run of equal letters, every letter but the first equals the letter right before it. So one comparison with the letter before says whether a letter is kept, and nothing has to be removed and checked again.

## Questions that lead there

1. Show `question`. Which letters are repeats, meaning equal to the letter right before them?
2. After one repeat is removed, how can you be sure no other is left? Show `one-per-call`, then step through it.
3. Which letters does each call read again? What does that cost for 1,000 equal letters?
4. Show the first stage of `first-of-each-run`. In a run of five equal letters, which ones go? Does the order of removals matter?
5. Can a removal ever make two different runs join? Show the rest of `first-of-each-run`.
6. So what do you need to know about one letter to decide whether it is kept?
7. What should one call do, and what does it hand to the next call? When does it stop?
8. Show `one-walk`, then step through it. Before each step, ask whether the letter marked now is kept or skipped.
9. A skipped letter may stand right before the letter you look at. Why is the comparison still right?
10. How many calls are waiting at the deepest point?
11. What if both letters of an equal pair were removed? Show `pairs-gone`, then step through it.

## Traps

- **Removing both letters of a pair.** Ask how many letters of the pair the task removes. Let them run `pairs-cancel-trap`.
- **Stopping after the first removal.** Ask what is still left once the first repeat is gone. Let them run `one-cut-trap`.
- **Removing every letter seen before.** Ask what happens when a letter comes back after a different one. Let them run `example-3`.
- **Reading before the first letter.** In Python, position -1 is the last letter, so a string that starts and ends alike loses its first letter. Let them run `example-3`.

## Prerequisites

- Comparing neighbouring letters in a string.
- Recursion: a case that stops, and a call on something smaller.
- Building an answer one letter at a time.
