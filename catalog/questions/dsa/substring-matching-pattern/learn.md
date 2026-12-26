## Pattern

Search for the fixed parts of a pattern in order, each one after the last.

## Key insight

The first copy of the front part leaves the most room for the back part. So one search finds the front part, and a second search looks for the back part after it ends.

## Questions that lead there

1. Show `question`. What can the star stand for, and can it stand for nothing?
2. Must the match cover all of `s`, or can letters be left over?
3. How would you do it with no cleverness? How many substrings does a text of 50 letters have?
4. Which letters of the pattern are fixed? What does the star do to them?
5. Say you have found the front part. What is left to check, and from which place? Show `place-both`, then step through it.
6. What if the front part appears twice? Show `first-copy` up to the later copy. What is left after it?
7. Now show the first copy. Is there anything after the later copy that is not also after the first?
8. So if the first copy fails, can any other copy work?
9. Could the second search begin where the front part begins? Show `shared-letter`, then step through it.
10. Could you just look at the two ends of `s`? Show `whole-string`, then step through it.
11. What does each search do when its part is empty?

## Traps

- **Letting the parts share a letter.** Ask: "Where may the back part begin?" Let them run `overlap-trap`.
- **Asking the match to cover all of s.** Ask what the letters left over do to the answer. Let them run `anchor-trap`.
- **Searching for the back part from the start of s.** Let them run `order-matters`, where the back part comes only before the front part.
- **Taking the last copy of the front part.** Ask what is left after it. Let them run `repeats`.
- **Searching on when the front part is missing.** Ask what a search for an empty back part returns. Let them run `absent-head`.

## Prerequisites

- Finding one string inside another, starting from a given place.
- Cutting a string in two at a given place.
