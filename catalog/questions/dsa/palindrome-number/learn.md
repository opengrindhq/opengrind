## Pattern

Take digits off the end of a number with remainder and division, and build the reverse from them. Half of the digits is enough.

## Key insight

Every digit in the back half has one partner in the front half. So reverse only the back half and compare it with what is left. With an odd number of digits, the middle one is its own partner and can be dropped.

## Questions that lead there

1. Show `question`. How would you check this by hand?
2. What is the shortest way to do that in code? Show `as-text`, then step through it. Why does a negative number always fail?
3. Now without text. How do you get the last digit of a number, and how do you remove it?
4. If you add each digit you remove to the end of a new number, what does that number spell?
5. What could go wrong if you reversed all of a number near the 32-bit limit?
6. Show `partners` up to the pairs. Which digits do you need to reverse to compare every pair?
7. You can't see how many digits there are. How can you tell from `x` and `half` that you are at the middle? Show `odd-digits`, then step through it.
8. What is the last digit of `half` there, and what do you do with it? Show `even-digits`. What is different?
9. Show `digits-differ`. Why does neither check pass?
10. What happens to `half` if the first digit you move is a zero? Show `lost-zeros`, then step through it.

## Traps

- **The middle digit.** Ask: "Where does the 3 of 12321 end up?" Let them run `odd-middle`.
- **A zero at the end.** Ask: "What would the first digit have to be?" Let them run `trailing-zero`.
- **Ruling out zero itself.** Zero ends in zero, but it reads the same both ways. Let them run `zero`.
- **Negatives.** Ask: "Where does the minus sign go when you read backwards?" Let them run `negative-nine`.

## Prerequisites

- Remainder and whole-number division by 10.
- Reading a loop that stops at a condition, and checking the boundary by hand.
