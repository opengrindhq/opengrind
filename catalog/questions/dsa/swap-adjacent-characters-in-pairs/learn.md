## Pattern

One pass over the string, a pair at a time, swapping inside a list of letters.

## Key insight

The pairs share no letters, so each swap is finished the moment it is made. Swap the letters at `i` and `i + 1`, then move `i` past both. Stop when `i` has no partner, and that last letter stays where it is.

## Questions that lead there

1. Show `question`. Which letters change places, and which one stays?
2. Where does the first letter go? Where does the second one go?
3. You could build a whole new string for every swap. How many letters would that copy for a string of 100,000?
4. Can a swap in one pair ever change a letter of another pair? So is there any need to copy between swaps?
5. What could you turn the string into, so that single letters can be changed?
6. If `i` is on the first letter of a pair, where is its partner?
7. Show `pairs`, then step through it. After a swap, where should `i` go next? What would happen if it moved by only one?
8. What must be true about `i + 1` before you swap?
9. Now build the answer by adding pairs to an empty list. Ask what `hello` gives, then step through `dropped-last`.
10. What does the loop do with one letter? With none?

## Traps

- **Losing the last letter.** Ask: "Which pair is the last letter in?" Let them run `three-letters`, then show the picture of the version that adds only pairs.
- **Moving by one place after a swap.** The first letter is then swapped again and again, until it is last. Let them run `example-3`.
- **Reading past the end.** Ask what comes after i when i is on the last letter. Let them run `single-letter`. In JavaScript the test still passes, because joining the list skips a missing value, so ask them to print the list.
- **Taking 1 from the length of an empty string in C++.** The length has no negative values, so the result wraps round to a huge number. Adding 1 to i instead, and comparing that with the length, avoids it. Let them run `empty`.

## Prerequisites

- Reading a letter of a string by its index.
- Swapping two values.
- Strings that can't be changed, and turning one into a list of letters.
