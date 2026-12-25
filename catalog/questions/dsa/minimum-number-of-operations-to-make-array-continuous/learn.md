## Pattern

Sort the different values, then slide a window: for each start, keep the values that fit in a run of `n` consecutive numbers.

## Key insight

Count what can stay, not what must change. The values that stay are different and lie inside one run of `n` numbers, so the answer is `n` minus the most different values one run can hold. When the run moves up, a value that already fitted still fits unless it is below the new start. So the right end never moves back.

## Questions that lead there

1. Show `question`. What must be true of the finished list?
2. An element can become anything. So which choice is the hard one: what to change it to, or which elements to leave alone?
3. Which elements can stay together? Show `keep-and-fill` up to the run. Why does only one of the 5s stay?
4. How many elements are left over, and how many numbers of the run are missing? Now show the changes.
5. So what do you want one run to hold as many of as possible?
6. Would it ever help to start a run at a number that isn't in the list?
7. If the run starts at `low` and has `n` numbers, what is its last number?
8. How would you find the best run with no cleverness? Show `every-start`, then step through it.
9. The run from 1 held 4, 5 and 8. When the run starts at 4 instead, do you need to check them again?
10. What order would put the values of one run side by side?
11. Once one value is too big for the run, what do you know about the ones after it? Show `slide`, then step through it.
12. Could the right end ever need to move back?
13. There is a loop inside a loop. How many times does the right end move in total?

## Traps

- **Counting repeats.** Ask: "Can four copies of the same value all stay?" Let them run `duplicate-trap`.
- **A run that is one too long.** Ask: "Four numbers in a row start at 1. Where do they end?" Let them run `span-trap`.
- **Taking n after the repeats are gone.** Ask: "How long is the finished list?" Let them run `six-equal`.

## Prerequisites

- Sorting a list and removing its repeats.
- A pass over a list with two indices that both move forward.
