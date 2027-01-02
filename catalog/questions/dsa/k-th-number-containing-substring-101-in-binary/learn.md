## Pattern

Scan a range in order with a simple check on each number: slide a window of three digits over it, count the matches, and stop at the k-th.

## Key insight

Three neighbouring digits are 101 exactly when, read as a number, they are 5. A number here has at most 16 digits, so checking one is cheap, and checking in increasing order makes the k-th match the answer.

## Questions that lead there

1. Show `question`. Write 10 in binary. Is it special? What about 12?
2. How did you check 12 by eye? Which digits did you compare with 101, and in what order?
3. How can code bring any three neighbouring digits to the end of the number, and keep only those three?
4. What number is 101 in binary? So what do you compare the three digits with? Show `windows`, then step through it.
5. In the row for 12, why are there no more windows to read after the last one? Why do the zeros in front do no harm?
6. Now you can check one number. In what order should you check the range, and what do you have to remember? Show `scan`, then step through it.
7. Why is the number you stop on the k-th smallest? What was never checked?
8. What do you return when the numbers run out before the count reaches `k`?
9. At most how many windows is that for the biggest range? Is that fast enough?
10. Would one test of `x & 5` against 5 do the same job? Which digit does it never read? Show `mask`, then step through it.

## Traps

- **Skipping the middle digit.** Testing `x & 5` against 5 asks only about two digits. Ask what it says about 7, then let them run `bitmask-trap`. The picture of the wrong check shows it going wrong on a range.
- **Reading only the last three digits.** Ask where 101 sits in 20, which is 10100. Let them run `example-4`.
- **Returning the count instead of the number.** Ask what the function should give back for one special number on its own. Let them run `single-hit`.
- **Running out of numbers.** Ask what happens when k is one more than the special numbers in the range. Let them run `k-past-end`.
- **Leaving out the top of the range.** Both ends belong to the range. Let them run `top-single`, where the only number is the last one.

## Prerequisites

- Reading a number in binary.
- Shifting a number right, and keeping its last digits with `&`.
