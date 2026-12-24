## Pattern

Divide and conquer: cut the string where no answer can lie, then solve each piece the same way.

## Key insight

A letter that appears fewer than k times in the whole string can't be in any substring that qualifies. So every such substring lies wholly between copies of that letter, and each piece is the same question on a shorter string.

## Questions that lead there

1. Show `question`. Why does zzzz qualify, and why does the run stop there?
2. How would you find the longest one with no cleverness at all? Show `every-run`, then step through it.
3. How many substrings is that for 10,000 letters?
4. Show `one-weak-letter` with the string, then the weak letter. The whole string has one c, and k is 2. Could any substring that takes in the c qualify?
5. Which cells of the grid does that rule out? Now show what it rules out.
6. Where can the answer still be? What question do you ask of each side?
7. The whole string has three a's. Does that make the a in abbb safe? Show `cut-pieces`, then step through it.
8. When can you stop cutting a piece and keep it whole?
9. What does an empty piece give?

## Traps

- **Trusting the counts of the whole string.** Ask: "Is a letter that is common overall still common inside this piece?" Let them run `global-trap`.
- **Cutting only once.** Ask what happens when a piece still has a weak letter. Let them run `split-once-trap`.
- **Asking for more than k copies.** Ask whether exactly k is enough. Let them run `strict-trap`.

## Prerequisites

- Counting letters with an array or a map.
- A function that calls itself on a smaller input.
