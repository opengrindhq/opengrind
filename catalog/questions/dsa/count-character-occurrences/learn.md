## Pattern

A single pass over a string, keeping one running count.

## Key insight

Each letter can be judged on its own, once. A match adds one, anything else adds nothing, and there is never a reason to go back.

## Questions that lead there

1. Show `question`. How many times does `c` appear, and how did your eyes find out?
2. Suppose you can only find the first match. How could you use that again to count them all? Show `restart`, then step through it.
3. Which letters get read in every round? Do they tell us anything new the second time?
4. What happens with 100,000 letters that all match?
5. After you count a match, which letters still need checking?
6. So what is the one thing to remember as you move on? Show `one-pass`, then step through it.
7. What does the count mean after three letters? After the last one?
8. Could any method skip some letters and still be sure?

## Traps

- **Stopping one letter early.** Ask: "Which positions does your loop visit?" Let them run `last-char-trap`.
- **Returning at the first match.** That answers "is it there?", not "how many?". Let them run `all-equal-run`.
- **Counting a run of equal letters as one.** Ask what two letters side by side should add. Let them run `example-2`.

## Prerequisites

- Looping over the characters of a string.
- Comparing two characters.
