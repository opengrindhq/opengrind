## Pattern

Digit DP: choose a number's digits from the left, and store how many ways each kind of start can be finished.

## Key insight

Once a start is below the bound, its later digits are free. Two such starts with the same digits left, remainder and digit sum are finished by exactly the same digits. So count once and reuse.

## Questions that lead there

1. Show `question`. Why does 20 count, but not 23 or 35?
2. How would you count them with no cleverness at all? Show `every-multiple`, then step through it.
3. How many numbers is that from 1 to a billion, with K = 1?
4. Suppose you could count from 0 up to any bound. How would that give you the range? Show `take-off`.
5. Count up to 32 with K = 4. If the first digit is 2, what can the last digit be? And if the first digit is 3? Show `walk`, then step through it to 32.
6. What is left to check once every smaller digit is done?
7. Now take off the numbers below 21. Which rows do we already know? Step to the end.
8. Longer numbers: with K = 4, which last digits finish the start 14? And the start 50? Show `same-ending`.
9. Why are they the same digits? What do 14 and 50 have in common?
10. So what is worth storing, and under which three numbers? How many counts can there be for 10 digits and K = 100?

## Traps

- **Forgetting the bound itself.** It is in none of the pieces. Let them run `fifty-two-bound`: without the last check the answer is 4, not 5.
- **Counting 1 as a prime.** Then 1 and 10 count too. Let them run `one-is-prime-trap`.
- **Taking off the count up to A.** That drops A when A qualifies. Let them run `example-3`, where the answer becomes 0.
- **Storing counts without the remainder.** Starts that need different last digits then share one count. Let them run `random-mid`.
- **Letting the bound's own digit be free.** Numbers above the bound slip in. Let them run `example-2`, where the answer should be 0.

## Prerequisites

- Recursion, and storing answers so they are worked out once.
- Remainders, and how a remainder changes when a digit is added at the end.
