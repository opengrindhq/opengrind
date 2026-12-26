## Pattern

Check every number in a small range against a definition, and count the ones that pass.

## Key insight

The range holds at most 10,000 numbers, and one check takes at most five digit steps. So checking every number is fast enough, and the only real work is getting one check right.

## Questions that lead there

1. Show `question`. Which numbers between these two ends are symmetric, and how did you decide?
2. How many numbers can the range hold at the largest limit? Is it fine to look at each one?
3. How many digits can a number have here? Which of those lengths can be cut into two equal halves?
4. Take 1230. How would you get the digits of each half, and what do you compare?
5. Show `halves`, then step through it. Why does 1230 count, and why does 1231 not?
6. Does a symmetric number have to read the same backward? Show `mirror`, then step through it.
7. What should happen to 101? Show `odd-length`, then step through it. What did this code forget?

## Traps

- **Reading the number backward.** Ask whether the digits have to match, or only the sums. Let them run `palindromic-vs-symmetric`.
- **Counting numbers with an odd number of digits.** Ask what the definition asks for before any sum. Let them run `all-odd-digit-range`.
- **Stopping before the high end.** Ask whether the high end itself is checked. Let them run `single-number-sym-two-digit`.

## Prerequisites

- A loop over a range of integers.
- Getting the digits of a number, from its text or by dividing by 10.
- Telling whether a number is even.
