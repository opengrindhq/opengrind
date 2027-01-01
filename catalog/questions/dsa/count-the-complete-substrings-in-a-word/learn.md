## Pattern

Cut the word where the neighbour rule breaks, then move a window of fixed length over each piece, once for each number of different letters.

## Key insight

A complete substring with `m` different letters has exactly `m × k` letters. With 26 letters in the alphabet, at most 26 lengths are worth checking.

## Questions that lead there

1. Show `question`. Which substrings of this word are complete?
2. How would you count them with no cleverness? Show `every-start`, then step through it.
3. Why may we stop at a pair that is too far apart, but not at a count that is wrong?
4. How many substrings can 100,000 letters have?
5. Two neighbours are 3 apart. Which substrings does that rule out? Show `cut`, then step through it.
6. What about two neighbours that are exactly 2 apart?
7. Take a complete substring with `m` different letters. How long is it?
8. So how many lengths must we try?
9. The window moves one place. Which counts can change?
10. How can one number tell us that every count is right? Show `windows`, then step through it.
11. Look at the white cells at the end. Why were they never checked?

## Traps

- **Cutting at a distance of exactly 2.** Ask them to read the rule again: at most 2. Let them run `two-apart-trap`.
- **Forgetting to cut at all.** Counts alone accept `b` next to `y`. Let them run `example-3`.
- **Checking only how many different letters the window has.** `bbbd` has two, but neither appears twice. Let them run `example-4`.
- **Trying only the longest length.** A piece with three letters can hold complete substrings with one or two. Let them run `example-2`.
- **Not lowering `good` when a count passes `k`.** The letter was right and now is not. Let them run `all-same-letter`.
- **Not raising `good` when a count falls back to `k`.** The letter that leaves can make a count right. Let them run `two-same-letters`.

## Prerequisites

- Counting letters with an array of 26 places.
- Moving a window of fixed length along a list.
