## Pattern

Try every start and every direction, build each number one digit at a time, and count the primes in a hash map.

## Key insight

A walk is only a start and a direction, so there are few enough to try them all. Each new digit turns the last number into the next one: times 10, plus the digit.

## Questions that lead there

1. Show `question`. Which numbers does the tinted walk make? What would the walk from the other end of that row make?
2. What do you need to know to describe one walk completely?
3. So how many walks does a grid of 6 by 6 have, and how long can a number get? Is that too many to try?
4. You have 63 and the next digit is 7. How do you get 637 without reading the 6 and the 3 again?
5. Show `both-ways`, then step through it. Before each step, ask which number comes next and whether it counts.
6. Stop at the second 11. Why does it count again, when the cells are the same?
7. Stop at 21, which isn't prime. Should the walk end there?
8. How do you tell that a number is prime, and where can you stop looking for a divisor?
9. What do you need to remember about each prime as you go? Show `tally`, then step through it.
10. Two primes end on the same count. Which one do you return, and how does your code choose it?
11. What do you return when nothing was counted?

## Traps

- **Keeping the first prime on a tie.** Ask: "Every prime here was made once. Which one do you return?" Let them run `many-primes-tied`: the answer is 439, and the first prime found is 43.
- **Ending a walk at a number that isn't prime.** The next digit can still make a prime. Let them run `diagonal-mix`, where 56 fails and 563 is the answer.
- **Testing only the number at the end of a walk.** Let them run `column-of-digits`, where 11 is made on the way to longer numbers.
- **Reading each line one way only.** Let them run `column-of-digits` again: with walks down and right alone, 11 is made only once, and 139 wins a tie it should not be in.
- **Counting single digits.** 2, 3, 5 and 7 are primes, but not above 10. Let them run `two-cells-prime`, where 3 would win over 23.
- **Returning 0 when no prime is made.** Let them run `single-cell`.

## Prerequisites

- Walking a grid with a row step and a column step, and checking the edges.
- Testing whether a number is prime by trying divisors.
- Counting with a hash map.
