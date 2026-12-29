## Pattern

Letter counts to compare anagrams, and the greatest common divisor of the totals to limit how many pieces to try.

## Key insight

Every piece holds the same letters, so the number of pieces must divide every letter's total. That leaves only the divisors of the totals' greatest common divisor. Each one still has to be checked on the string, because totals don't say where the letters sit.

## Questions that lead there

1. Show `question`. Can two pieces have different lengths? Why not?
2. So what is the one number we are looking for, and which values can it take for 12 letters?
3. How can you tell whether two pieces are rearrangements of each other?
4. Show `every-length`, then step through it. Why does pieces of 5 have no row?
5. Stop at pieces of 3. The second piece matched the first. Why isn't that enough?
6. Suppose there are 8 a's and you cut 4 pieces. How many a's are in each? What about 3 pieces?
7. Show `fair-shares`, then step through it. Which numbers of pieces are left, and what do they have in common?
8. If the totals can be shared among 4 pieces, does a cut into 4 always work?
9. Should we try the most pieces first, or the fewest?
10. Show `fewer-cuts`, then step through it. Which rows were never read, and why is that safe?

## Traps

- **Trusting the totals alone.** Ask: "Both letters appear 3 times. Does that tell you what each piece holds?" Let them run `gcd-trap`: the answer is 6, not 2.
- **Comparing only the first two pieces.** Ask what the later pieces hold. Let them run `late-mismatch`.
- **Trying the fewest pieces first.** The whole string always passes, so the first match is the longest piece. Let them run `example-1`: the answer is 2, not 4.
- **Comparing the pieces letter by letter.** Ask whether the order inside a piece matters. Let them run `mirror-block`: the answer is 3, not 6.
- **Comparing which letters appear, not how many.** Ask whether two pieces made of a's and b's always match. Let them run `uneven-halves`: aaab and abbb would pass, which gives 4, not 8.

## Prerequisites

- Counting letters with a map or an array of 26.
- Divisors, and the greatest common divisor of two numbers.
