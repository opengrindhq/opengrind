## Pattern

Digit DP: walk along a bound from its first digit, and read from stored counts how many ways the digits after it can finish.

## Key insight

Once a digit is smaller than the bound's digit, every digit after it is free. How many ways free digits can finish depends only on how many there are and what sum they must still bring.

## Questions that lead there

1. Show `question`. Why does 20 count, but not 13 or 21?
2. How would you count them with no cleverness at all? Show `each-number`, then step through it.
3. How many numbers is that when the range runs from 1 to 10^22?
4. Suppose you could count from 0 up to any bound. How would two such counts give you the range? Show `two-counts`, then step through it.
5. Why was 3 put back at the end?
6. Now take the bound 121. If the first digit is 0, what may the other two digits be?
7. How many ways can two free digits add up to 3? And three free digits? Show `free-digits`, then step through it.
8. The first digit is 0 and the band is 2 to 3. Which cells of that grid do you add?
9. What if the first digit is 1, the same as the bound's? Show `walk`, then step through it.
10. Which number up to 121 is in none of the groups with a smaller digit?
11. How many cells does the grid of ways have when the bound has 23 digits?

## Traps

- **Dropping the low end.** The count up to the low end takes the low end off as well. Let them run `single-in-range`, which then gives 0 and not 1.
- **Forgetting the bound itself.** The walk only counts numbers that go below the bound at some place. Let them run `zero-digits` without that last check: it gives 2 and not 1, because 101 is added back without ever being taken off.
- **Freeing digits after an equal digit.** An equal digit keeps us on the bound, so the next digit is still capped. Let them run `wide-small`, where 1001 to 1999 slip in and the total is 1999.
- **Letting the counts grow.** The counts up to 10^22 pass 64 bits in C++ and Java. Let them run `full-span`.

## Prerequisites

- Filling a table where each row is built from the row above.
- Remainders, and why a difference of two remainders can be negative.
