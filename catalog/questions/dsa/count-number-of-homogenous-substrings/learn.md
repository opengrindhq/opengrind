## Pattern

Count substrings by where they end, in a single pass that carries one count from letter to letter.

## Key insight

Every substring has exactly one last letter. If a letter matches the one before it, the uniform substrings that ended there each grow by this letter, and the letter alone is new. So the count goes up by one. If the letter differs, only the letter alone is left, so the count is 1. Adding the count at every letter gives the answer.

## Questions that lead there

1. Show `question`. How many uniform substrings does the run `mmm` hold? Can you name them all?
2. How would you count them with no cleverness at all? Show `every-start`, then step through it.
3. In that picture, how many times is the last `m` read? How bad is that for 100,000 equal letters?
4. Now pick one letter and count only the uniform substrings that end there. In the string `aa`, which ones end at the second `a`?
5. If a letter matches the one before it, what happens to the uniform substrings that ended there?
6. What is left at a letter that differs from the one before it? Why is that 1 and not 0?
7. So what do you need to carry from one letter to the next? Show `by-last-letter`, then step through it.
8. Why is no substring missed or counted twice?
9. What if we only added the length of each run? Show `length-only`. What do the red cells have in common?

## Traps

- **Adding only the length of each run.** The substrings that start later in the run are missed. Let them run `double-letter`: it gives 2, and the answer is 3.
- **Going back to 0 when the letter changes.** A single letter is uniform, so the count goes back to 1. Let them run `example-2`: the string tomato gives 0, and the answer is 6.
- **Adding a run only when the letter changes.** The last run ends because the string does, so it is never added. Let them run `lone-letter`: it gives 0, and the answer is 1.
- **Leaving out the modulus.** Let them run `all-same-large`, where the full count is about 5 billion.

## Prerequisites

- Walking a string one letter at a time with a loop.
- Taking a total modulo a number, to keep it small.
