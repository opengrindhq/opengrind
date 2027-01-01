## Pattern

Walk away from the start in each direction, and end each walk at the first number that passes the test.

## Key insight

Every step away from `n` adds one to the distance. So the first prime on each side is the closest on that side, and only those two need comparing.

## Questions that lead there

1. Show `question`. Which prime is closest to 10, and how did you check?
2. How do you know a number is prime? How far do you need to try divisors?
3. What is the plainest way to find the closest prime? Show `measure-all`, then step through it.
4. In that walk, why did 7 join 5 and not replace it?
5. For `n = 1,000,000`, how many of those tests could matter?
6. Start at `n` and go down. You meet a prime. Can a prime below it be closer?
7. So what can each side offer, at most? Show `walk-out`, then step through it.
8. What do you return when one side is closer, and when both are the same distance away?
9. What is there below `n = 1`?

## Traps

- **Looking only upward.** Ask whether the first prime above is always the closest. Let them run `upward-trap`.
- **Returning one prime on a tie.** Ask what happens when both distances are equal. Let them run `four-tie`.
- **Walking down with no floor.** Ask where the walk down ends when there is no prime below. Let them run `example-3`.
- **Skipping the number you were given.** Ask how far a prime is from itself. Let them run `three`.
- **Stopping the divisor test short of the square root.** 25 is 5 × 5, so 5 must be tried. Let them run `example-4`.

## Prerequisites

- Loops and the remainder operator.
- What a prime number is, and testing one by trying divisors.
