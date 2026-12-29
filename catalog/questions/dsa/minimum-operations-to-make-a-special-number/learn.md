## Pattern

Work out which endings a valid number can have. Then make each ending as cheaply as possible by searching from the right.

## Key insight

Digits in front of the last two don't change whether a number is divisible by 25, so they stay for free. The later the ending's first digit is, the more digits stay.

## Questions that lead there

1. Show `question`. Why isn't one deletion enough here?
2. How many choices of digits to keep are there, if you try them all? What is that for 100 digits?
3. Is 100 divisible by 25? What about 700, or 52,700? So which digits of a number can make it fail? Show `last-two` and step through it.
4. Which pairs of last digits work? Which single digits work?
5. Say the number must end in 50. Which digits have to go, and which can stay? Show the first step of `latest`.
6. There are two 5s to choose from. Which is cheaper, and why? Step through `latest`.
7. The ending's first digit is at place `head`. How many digits stay? How many go?
8. What is the answer if none of the four endings can be made? Does a 0 in the string change that?
9. Now try all four. Show `endings` and step through it.
10. What happens if we forget the single 0? Show `lone-zero`.

## Traps

- **Forgetting the single 0.** Ask: "Is 0 divisible by 25?" Let them run `single-zero-trap`, where the near miss returns 4 and the answer is 3.
- **Searching for the first digit from the left.** Ask which digits then have to go. Let them run `example-4`, where using the first 5 returns 3 and the answer is 2.
- **Looking for the two digits side by side.** The digits between them can be deleted. Let them run `example-2`, where the 7 and the 5 are apart, so this version returns 4 and the answer is 2.
- **Stopping at the first ending that can be made.** Ask whether another ending could cost less. Let them run `closer-pair`, where stopping at 25 returns 2 and the answer is 1.

## Prerequisites

- Finding the last place of a character in a string.
- What it means for one number to be divisible by another.
