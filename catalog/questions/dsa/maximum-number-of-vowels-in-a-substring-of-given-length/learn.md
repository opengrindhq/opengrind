## Pattern

A fixed-size sliding window: a run of `k` letters that moves along a string, with its vowel count updated at the two ends.

## Key insight

Neighbouring windows share all but two letters. When the window moves one place, add 1 if the letter that enters is a vowel, and take off 1 if the letter that leaves is one. The count is right again after two checks, so one pass compares every window.

## Questions that lead there

1. Show `question`. How many runs of `k` letters does this word have?
2. How would you find the best run with no cleverness at all? Show `every-window`, then step through it.
3. What do the orange letters mean? How many letters in each row are really new?
4. Put `educ` and `duca` side by side. Which letter is only in the first? Which is only in the second?
5. You already know the count for `educ`. How do you get the count for `duca` without reading `d`, `u` and `c` again?
6. Show `slide`, then step through it. At each step, ask for the new count before moving on.
7. What happens to the count when a vowel enters and a vowel leaves? By how much can it change in one move?
8. Which letter has to enter for the last window to be compared? Where must the loop stop?

## Traps

- **The last window is skipped.** Ask which letter enters last, and whether the loop reaches it. Show the stops-early picture, then let them run `best-at-end`.
- **The first window is never compared.** Ask what the best should be before the first move. Let them run `best-at-start`.
- **Nothing leaves.** Ask how a window of 4 letters could hold 5 vowels. Let them run `example-4`.
- **The wrong letter leaves.** Moving to the next window drops the first letter of the old one, not its second. Ask which position that is. Let them run `best-inside`.

## Prerequisites

- Strings, and positions counted from zero.
- Keeping a count and a best value in a loop.
