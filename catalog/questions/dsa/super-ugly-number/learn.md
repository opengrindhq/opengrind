## Pattern

A k-way merge into one growing list. Each prime has a sorted row of products, and the list is built from its own earlier members, which makes it dynamic programming too.

## Key insight

Every super ugly number after 1 is an earlier one times a prime from the list. The list times one prime rises, so only the first product left in each row can be next. A heap holds that one product per prime and always has the smallest at the front.

## Questions that lead there

1. Show `question`. The primes are 2 and 3. Why is 5 crossed out, when 4 and 6 are not?
2. How would you find number `n` with no cleverness at all? Show `each-integer`, then step through it.
3. With only the prime 997, the fourth number is about a billion. How many integers would that test?
4. Take a super ugly number after 1 and divide it by one of its primes. Is the result super ugly?
5. So where does each new number come from?
6. Write the list times 2 as a row. If the list rises, what can you say about the row?
7. With one row per prime, which products could be the next number? Show `rows` at its start, then step through it.
8. At the sixth step, two rows hold 10. How many times is it listed, and which rows move on?
9. Look at 11 in that picture. How often was it compared before it was taken? What would that cost with 100 primes?
10. What could keep the products so that the smallest is always ready? Show `one-out-one-in`, then step through it.
11. In that picture, 10 is at the front twice. What does the code do the second time?

## Traps

- **Listing a product twice.** Ask: "6 is 2 times 3 and also 3 times 2. How many times should 6 appear?" Let them run `dupes-trap`.
- **Moving only one pointer on a tie.** Ask: "When one prime moves on, what does the other prime offer next?" Let them run `pair-trap`.
- **Leaving out 1.** Ask what the first number in the list is, and where 2 comes from. Let them run `first-ugly`.
- **Multiplying only the newest number.** With the primes 2 and 3, that gives 2, then 4, and 3 is skipped. Let them run `example-1`. Ask which earlier number still has a product to give.

## Prerequisites

- Lists and indices.
- Prime factors of a number, and dividing out a factor.
- A heap: adding an item, and taking out the smallest.
