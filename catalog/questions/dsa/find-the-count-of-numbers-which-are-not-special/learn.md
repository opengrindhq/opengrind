## Pattern

Count the special numbers instead of the rest, then subtract. Special numbers have one shape, so list that shape rather than testing the range.

## Key insight

A special number has exactly three divisors in all. Divisors come in pairs, so an odd count means one divisor pairs with itself, and the number is a square `p × p`. Any divisor of `p` between 1 and `p` would add to the count, so `p` must be prime. Those primes go no further than the square root of `r`.

## Questions that lead there

1. Show `question`. Are both ends in the range? Does a number count as its own proper divisor?
2. If a number has exactly two proper divisors, how many divisors has it in all?
3. How would you find every divisor of one number? What is the last `d` you need to try, and why?
4. Show `one-by-one`, then step through it. Why does the last step add one divisor and not two?
5. A number near a billion needs about 31,600 tries. What does that mean for a range of a billion numbers?
6. Show `pairs`, first part only. Can 20 ever have an odd count of divisors? What must be true of a number that has?
7. Show the second part. 16 has a column with one number twice. Why does it still not have three divisors?
8. Show the last part. What is different about 5?
9. If `p × p` is at most `r`, how large can `p` be? How could you find all the primes up to there?
10. Show `roots` and step until striking is done. Why was 2 enough?
11. Step on to 4 and then 5. Both squares are in the range. Which one counts, and why?

## Traps

- **Counting every square.** Ask for the proper divisors of 16. Let them run `composite-squares`.
- **Leaving out the top.** Ask whether the last number of the range can be special. Let them run `top-square`.
- **Forgetting the bottom.** Ask whether 4 and 9 belong to a range that starts at 10. Let them run `example-2`.
- **Counting 1 as special.** Ask how many proper divisors 1 has. Let them run `one-number`.
- **Counting the number itself.** Code that looks for two divisors in all finds the primes instead. Let them run `example-3`.

## Prerequisites

- What a divisor, a prime and a multiple are.
- Square roots, to know where to stop.
- An array of flags, one for each number.
