## Pattern

Find the best value with the awkward rule left out, then check the nearest allowed values on each side of it.

## Key insight

The total distance is least at the median, the middle number once they are sorted, and never gets smaller on the way out from it. So only the nearest palindrome on each side of the median can win.

## Questions that lead there

1. Show `question`. If all three numbers become 202, what does each one pay?
2. How would you find the best palindrome with no cleverness at all? Show `every-palindrome`, then step through it.
3. There are 109,998 palindromes below the limit. How many distances is that for 100,000 numbers?
4. Forget palindromes for a moment. Show `valley` at its first stage. Where is the total least?
5. Move the shared value one step right. Who pays less, and who pays more? Step `valley` on to check.
6. So where does the total stop falling?
7. The middle number is 198, not a palindrome. Which palindromes are still worth checking, and why can we ignore the rest?
8. How would you build the palindromes nearest to 198 without searching? Show `near`, then step through it.
9. What is the nearest palindrome below 100? Does mirroring a front half of 100 find it?
10. Show `compare`, then step through it. Which candidates could never have won?

## Traps

- **Checking only the palindrome below the median.** Ask what lies just above it. Let them run `above-is-cheaper`.
- **Keeping only the palindrome nearer to the median.** Ask how many numbers sit on each side of it. Let them run `closer-costs-more`.
- **Starting from the average.** One far number pulls the average away from the middle. Let them run `three-spread`.
- **Taking the middle position without sorting.** Ask what the middle of an unsorted list tells you. Let them run `small-odd`.
- **Mirroring only halves with the same number of digits.** Ask for the largest palindrome allowed. Let them run `limit-value`.
- **A 32-bit total.** In C++ and Java, ask how large the bill can get for 100,000 numbers. Let them run `random-large`.

## Prerequisites

- Sorting an array and reading its middle position.
- Taking a number apart as digits and putting it back together.
