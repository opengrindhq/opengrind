## Pattern

Skip whole groups of a known size, then divide inside the one that holds the answer.

## Key insight

Numbers with the same digit count all take the same number of positions. So a whole group of them can be passed with one subtraction. Inside the group, one division finds the number, and the remainder finds the digit.

## Questions that lead there

1. Show `question`. Which number holds position 15, and which of its digits is it?
2. How would you find position `n` with no cleverness at all? Show `one-by-one`, then step through it.
3. How long would that take for a position near two billion?
4. How many positions do 1 to 9 take together? How many do 10 to 99 take? How did you get that without counting?
5. For position 198, which groups can you pass whole? Show `jump-and-divide` at its start, then take the first two steps. What does the 9 that is left count from?
6. How many digits come before the ninth one? Each number here takes three, so how many whole numbers is that, and what is left over?
7. Take the next two steps. What did the quotient give, and what did the remainder give?
8. How many jumps would position 1,000,000 take?
9. How do you know when to stop jumping? What if `n` is exactly the size of a group?

## Traps

- **Not subtracting the groups already passed.** Ask what the position counts from once 1 to 9 are crossed out. Let them run `twelve`.
- **Counting zero.** Ask which number the line begins with, and how many one-digit numbers that makes. Let them run `nineteen`.
- **Jumping when n equals the group's size.** Ask which number holds position 9. Let them run `nine`, then `end-of-ninety-nines`.
- **Dividing n instead of n minus 1.** Ask how many digits come before the first digit of a group. Let them run `eleven`.
- **Keeping a group's size in a 32-bit integer.** Ask how many positions the nine-digit numbers take. In C++ or Java, let them run `top-of-range`.

## Prerequisites

- Division with a remainder.
- How many numbers have two digits, three digits, and so on.
- Turning a number into text to read one of its digits.
