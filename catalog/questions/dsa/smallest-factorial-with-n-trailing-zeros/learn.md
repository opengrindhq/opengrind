## Pattern

Binary search on the answer: the numbers that are too small all come before the numbers that are enough, so one check in the middle rules out a whole side.

## Key insight

Each 5 inside the numbers from 1 to m gives m! one zero. A larger m only adds 5s, so the zero count never goes down, and the first m that is enough can be found by halving.

## Questions that lead there

1. Show `question`. Could we work out the factorial and look at its end when n is a hundred million?
2. What does a number need inside it to end in a zero? And in two zeros?
3. A ten is two times five. Which of the two runs out first in a factorial, and why?
4. Show `climb`, then step through it. Which numbers add a zero? Stop at 25: why does it take two steps?
5. When can the climb stop, and why is that number the smallest?
6. How many first 5s are there up to 28, without looking at each number? How many second 5s?
7. If 20! has too few zeros, what do you know about 19!, and about 1!?
8. If 30! has enough, which numbers can no longer be the smallest? Is 30 itself one of them?
9. Which number is surely big enough to start from, for any n?
10. Show `halving`, then step through it. At each step, ask which side goes before showing it.
11. What if the count stops at the multiples of 5? Show `missed-five`, then step through it. When does 25 get lost?

## Traps

- **Counting only the multiples of 5.** Ask: "How many times does 5 divide 25?" Let them run `six-zeros`, then step through the picture of the forgotten 5.
- **Stopping after the second 5.** Adding one more division fixes 25 but not 125, which holds three 5s. Let them run `thirty-one-zeros`.
- **Looking for exactly n zeros.** The count jumps from 4 to 6 at 25, so a search that waits for an exact match finds nothing. Let them run `five-zeros`.
- **Returning the first exact match.** Several numbers in a row share a count, so a match may not be the smallest. Let them run `example-1`.
- **Starting the range at zero.** With n = 0 the search then returns 0, but the answer must be positive. Let them run `example-2`.
- **A top end that is too low.** Four times n looks close, but it can miss the answer. Let them run `example-1`.

## Prerequisites

- Binary search on a sorted list.
- What a factorial is, and whole-number division.
