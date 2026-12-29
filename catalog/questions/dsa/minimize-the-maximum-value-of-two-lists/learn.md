## Pattern

Binary search on the answer: pick a limit, test it with a few counts, and rule out every limit on one side.

## Key insight

A limit works when three counts are large enough: the numbers the first list can hold, those the second can hold, and those at least one of them can hold. Each count is one division. A larger limit never fails where a smaller one passed.

## Questions that lead there

1. Show `question`. Why can't the first list take 3? Why must the largest number be at least 5?
2. Take divisors 2 and 3. Which list can hold 2? Which can hold 3, 5 and 6?
3. A number fits only one list. Which list should get it?
4. With no cleverness at all, how would you find the smallest limit that works? Show `sort-numbers`, then step through it.
5. At the last step, what do the numbers either list can hold have to cover?
6. How many steps is that when the answer is 2 billion?
7. How many numbers up to 8 can the first list hold? Can you say it without listing them? Show `three-counts` up to the first list.
8. Do the same for the second list. Which numbers are lost to both lists? Show the rest of `three-counts`.
9. The two lists together have enough numbers up to 8. Why is 8 still too small?
10. A limit fails. What do you know about the smaller ones? And if it passes, what about the larger ones?
11. Name a limit that surely works. How many numbers can a divisor of 2 or more rule out?
12. Show `halve-limits`, then step through it. When a limit passes, why does `hi` move onto `mid` and not below it?

## Traps

- **Checking each list alone and stopping there.** Ask whether both lists may be counting on the same number. Let them run `two-odd`.
- **Checking only the two lists together.** Ask how many of those numbers the first list can hold. Let them run `crowded-first-list`.
- **Using the product of the divisors.** Ask for the smallest number that both 4 and 6 divide. Let them run `two-odd`, where both divisors are 2.
- **Starting the search too low at the top.** Ask how many numbers are left when every second one is lost. Let them run `triple-three` with the sum of the counts as the top.
- **Multiplying the divisors in 32 bits.** Ask how large the product can get. Let them run `limit-counts`.

## Prerequisites

- Integer division, and what it says about multiples.
- The least common multiple of two numbers, from their greatest common divisor.
- Binary search on a sorted list.
