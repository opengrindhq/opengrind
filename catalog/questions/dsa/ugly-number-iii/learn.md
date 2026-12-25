## Pattern

Binary search on the answer: pick a limit, count how many ugly numbers are up to it, and rule out every limit on one side.

## Key insight

The count up to any limit takes seven divisions, and it never drops as the limit grows. So the nth ugly number is the smallest limit whose count reaches n.

## Questions that lead there

1. Show `question`. Which numbers are blue, and why is 12 there only once?
2. With no cleverness at all, how would you find the blue number in place n? Show `test-each`, then step through it.
3. How many tests is that when the answer is 2 billion?
4. Look at the row of numbers found so far. How many multiples of 2 are there up to 12? Can you say it without listing them?
5. Do the same for 3 and 4, and add them up. Show `one-count` up to the multiples of each number. Which numbers were counted too often?
6. Which numbers do both 2 and 4 divide? Is 8 the first of them?
7. Take away what each pair shares. Show the next stage of `one-count`. How often is 12 counted now, and how do you repair it?
8. Raise the limit by one. Can the count go down? Show `count-grows`, one stage at a time.
9. You count at one limit and there are enough. Which limits are settled? What if there are too few?
10. Name a limit that surely has n ugly numbers. What do the multiples of the smallest number tell you?
11. Which limit should you try first? Show `halve-limits`, then step through it.
12. When the count is enough, why does `hi` move onto `mid` and not below it?

## Traps

- **Adding the three counts with no correction.** Ask which numbers are counted more than once. Let them run `overlap-trap`.
- **Leaving out the numbers all three divide.** Ask how often 30 is counted after the pairs are taken away. Let them run `triple-overlap-trap`.
- **Using the product of a pair.** Ask for the first number that both 2 and 4 divide. Let them run `powers-of-two`.
- **Stopping when the count equals n.** Ask whether the limit they stopped at is ugly. Let them run `mixed-small-pair`.
- **Testing numbers one at a time.** Ask how long that takes when n is near a billion. Let them run `dense-large`.

## Prerequisites

- Integer division, and what it says about multiples.
- The least common multiple of two numbers, from their greatest common divisor.
- Binary search on a sorted list.
