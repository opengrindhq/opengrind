## Pattern

Count the good substrings by where they end. For each end, one sum says how many starts work. It is a form of sliding window.

## Key insight

For one end, the start has two limits. It must come after the last consonant, and all five last vowels must be inside. So the starts that work go from just after the consonant to the earliest of the five last places.

## Questions that lead there

1. Show `question`. Which substrings of this word could never count, and why?
2. How would you count the good ones with no cleverness at all? Show `every-start`, then step through it.
3. Why can we stop reading at the `b`?
4. Look at one row. Once a cell is green, why does the row stay green until a consonant or the end?
5. Now look down one column, so the end stays put. Where do the green cells sit?
6. For that end, what stops the start from going further left?
7. What stops the start from going further right? Which of the five vowels goes missing first?
8. If the consonant is at 1 and the earliest last place is 3, how many starts work?
9. So what do you need to remember? Show `last-places`, then step through it.
10. At the `b`, why must all five last places be forgotten?
11. What should a column add while a vowel is still at -1?

## Traps

- **Letting a consonant sit inside.** Ask what the letter x does to the substrings that cross it. Let them run `consonant-splits`.
- **Keeping the old places after a consonant.** Ask whether the first letter u can help a substring that starts after the letter b. Let them run `example-4`.
- **Counting one substring for each end.** Ask how many starts work when the substring ends at the first letter o. Let them run `heavy-u`.
- **Using the latest of the five places.** Ask which vowel goes missing first as the start moves right. Let them run `exact-run`.

## Prerequisites

- A single pass with a running total.
- Counting the places from `p` to `q`, both included: there are `q - p + 1`.
