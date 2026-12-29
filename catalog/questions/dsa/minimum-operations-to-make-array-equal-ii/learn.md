## Pattern

Look at the difference at each position, find what a move can never change, then count the work instead of acting it out.

## Key insight

A move carries exactly `k` from a value that is too high to one that is too low. So the answer is everything that is too high, divided by `k`. It works only if each difference is a multiple of `k` and the differences add up to zero.

## Questions that lead there

1. Show `question`. Which values of nums1 are too high, and which are too low? By how much?
2. What does one move do to a value that is too high and one that is too low? Show `blocks` before any move, then step through it.
3. How many blocks were above the line at the start? How many moves did it take?
4. Would it change the count if the first block went to a different space?
5. Could three moves have been enough? How much can one move take off the total that is too high?
6. Take 0 with a target of 4 and a k of 3. Which values can it become? Show `leftover`, then step through it.
7. Now nums1 is 1, 2 and nums2 is 2, 2, with a k of 1. Every difference is a multiple of 1. Is there a way? Show `unpaired`, then step through it.
8. What does a move do to the total of nums1? What must the differences add up to?
9. Put the two checks and the count into one loop. Show `one-pass`, then step through it, asking for both sums before each step.
10. What can a move do when k is 0?

## Traps

- **Never comparing the totals.** Ask: "Where does the missing 1 come from?" Let them run `sum-mismatch-trap`: the result is 0, but the answer is -1.
- **Never checking the multiples.** Differences that cancel look safe. Let them run `balanced-but-not-multiples`: the result is 1, but the answer is -1.
- **Forgetting that k can be 0.** The remainder test divides by zero. Let them run `zero-k-equal`: the code crashes or returns -1, but the answer is 0.
- **Adding up every difference, high and low.** That counts both ends of each move. Let them run `example-1`: the result is 8, not 4.
- **A 32-bit sum.** In C++ or Java, let them run `solvable-large`: the total too high is about 70 billion, so a 32-bit sum wraps around.

## Prerequisites

- A single pass over two lists together.
- Testing for a multiple with a remainder.
- Seeing that adding and taking the same amount leaves a total unchanged.
