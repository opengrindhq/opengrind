## Pattern

Count something easier that allows too much, then remove the extra by inclusion-exclusion.

## Key insight

For a fixed length, each prime can be shared between the numbers on its own, if 1s are allowed. The sequences that hold a 1 then come off with alternating signs, because a sequence with several 1s is taken away several times.

## Questions that lead there

1. Show `question`. Which sequences multiply to 12? Name a few.
2. Say the first number is 2. What must the rest multiply to?
3. So how could you count them from smaller answers? Show `first-number`, then step through it.
4. How many divisors does X have when `nums` is 99 and 99? And with four 99s?
5. Fix the length at two. In how many ways can two numbers share the two 2s? Show `dividers`.
6. Does it matter for the 3 where the 2s went? Show `slots`, then step through it.
7. Look at the six sequences of two numbers. Show `pairs` up to the six sequences. Which ones don't belong?
8. With three numbers, take away every sequence with a 1 in the first place, then the second, then the third. What happens to 1, 1, 12? Show `signs`.
9. Put it together for every length. Show `remove-ones`, then step through it.
10. What is the longest sequence you need to look at, and why?

## Traps

- **Adding the sequences with a 1 instead of taking them away.** Ask: "Did the total go down when you removed them?" Let them run `example-1`.
- **Taking away once and stopping.** Ask how often 1, 1, 12 was taken away. Let them run `example-2`.
- **Stopping the length at the largest exponent.** Ask how long a sequence can be when every exponent is 1. Let them run `example-1`.
- **Factorials that stop too soon.** Ask for the largest top number in C(a + m - 1, m - 1). Let them run `max-pair`.
- **A count below zero.** In C++, Java and JavaScript, the remainder of a negative number is negative. Ask what the code returns if the total ends below zero. Let them run `max-four` if they reduce at every step, or `mixed-small` if they reduce once at the end.

## Prerequisites

- Prime factors and exponents.
- C(n, r), the number of ways to choose r things from n.
- Working modulo a prime, with the inverse of a factorial.
