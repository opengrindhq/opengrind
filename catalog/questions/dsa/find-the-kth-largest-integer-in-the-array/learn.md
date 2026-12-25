## Pattern

Sort with a rule that fits what "larger" means. The values are strings, so the default order is the wrong one, and we give the sort a key of our own.

## Key insight

With no leading zeros, a longer string is a larger number. Strings of equal length compare exactly like text. Sort by those two parts, and the k-th largest is one lookup.

## Questions that lead there

1. Show `question`. Which number takes place k here, and how did you tell?
2. A number can have 100 digits. What could go wrong if you turned each string into an integer?
3. Which is larger, 9 or 120? What does text order say? Show `by-place` up to the text reading.
4. Now show the digits lined up by place. What does 120 have that 9 doesn't? Why can that digit never be a zero?
5. When two strings have the same length, what decides? Show the last part of `by-place`.
6. Now you can compare any two. How would you find place k by counting alone? Show `count-each`, then step through it.
7. How many comparisons is that for 10,000 numbers?
8. What one piece of work would answer the question for every k? Show `sort-keys`, then step through it.
9. In a list from largest to smallest, at which position does place k sit?

## Traps

- **Comparing as text.** Ask where 9 lands next to 100 when strings are sorted as plain text. Let them run `longer-wins`.
- **Sorting by length alone.** Ask what happens to strings of the same length. Let them run `same-length-trap`.
- **Dropping repeats.** Ask which place the second copy of the top value takes. Let them run `repeats-count`.
- **Using k as the position.** Ask what position the largest number sits at. Let them run `k-is-last`.

## Prerequisites

- Sorting with a key or a comparison of your own.
- Place value: what a digit in the tens or the hundreds is worth.
