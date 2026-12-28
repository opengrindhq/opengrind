## Pattern

Read every substring as a number, growing it one digit at a time. Keep each prime value once, and test a value with trial division: try small divisors in turn, and stop once `d × d` is more than the value.

## Key insight

Ten digits give only 55 substrings, so all of them can be read. The cost is in proving one large value prime. Divisors come in pairs, and the smaller one is never above the square root. So a ten-digit value needs at most 100,000 tries, not billions.

## Questions that lead there

1. Show `question`. How many substrings do these four digits have? How many do ten digits have?
2. You have read 23 and the next digit is 3. How do you get 233 without reading the first two digits again?
3. What number is 02? Does a zero in front need a rule of its own?
4. Show `read-all`, then step through it. At each orange cell, ask why the value is not kept again.
5. At the last step, which kept prime is left out of the sum, and why? What if only one prime had been kept?
6. How would you check that 23 is prime with no cleverness at all? How many tries would a ten-digit prime take that way?
7. If 3 divides 33, which other divisor do you know now? Could both numbers of a pair be above the square root?
8. So when can the search stop? Show `stop-early`, then step through it. At the end, ask why no orange number can divide 23.
9. What does the search do with 1, and what must happen before it starts?
10. What if we remembered the texts we had seen, and not their values? Show `kept-as-text`, then step through it.

## Traps

- **Counting the same prime twice.** Ask: "The digit 7 is there twice. How many values is that?" Let them run `dup-sevens`.
- **Remembering texts, not values.** Ask: "Are 02 and 2 different numbers?" Let them run `leading-zero-pair`.
- **Calling 1 prime.** Ask: "How many divisors does the search try for 1?" Let them run `single-digit-one`.
- **Stopping one short.** Ask: "Which number shows that 9 is not prime?" A search that ends just before the root calls 9 prime. Let them run `nines`.
- **Expecting three primes.** Ask: "What do you add when only one prime was kept?" Code that reads three items from the list fails. Let them run `single-digit-prime`.

## Prerequisites

- Two nested loops over the start and end of a substring.
- A set: adding a value and asking whether it is there.
- The remainder operator, and what a square root is.
