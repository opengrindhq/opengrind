## Pattern

Prefix sums over one copy of a repeating array: a division covers the whole copies, and one kept sum covers the leftover.

## Key insight

Every whole copy adds the same amount, so a multiplication covers them all. Counting from position 1, the leftover is always the front of `nums`, and its sum can be kept in advance. Then a range is the sum up to R minus the sum up to L − 1.

## Questions that lead there

1. Show `question`. Which value is at position 100? How did you find it without writing the array out?
2. How would you answer one query with no cleverness? Show `every-position`, then step through it.
3. How many values would that read for a range of a billion positions?
4. Take the first 7 positions. How many whole copies of `nums` do they hold, and what does each one add?
5. Which values are left over after those copies? Where in `nums` does the leftover start, for any x?
6. What could you work out once, so that you never add up a leftover again? Show `build`, then step through it.
7. Show `up-to`, then step through it. What happens when x is a multiple of n? When x is 0?
8. For the query from 3 to 7, which positions does the sum up to 7 hold that you don't want? Show `subtract`, then step through it.
9. What if you divided the length of the range instead? Show `wrong-leftover`, then step through it.
10. How large can a sum get, and which integer type holds it?

## Traps

- **Taking the leftover from the front of nums for a range that starts elsewhere.** Ask: "Which values are in the range from 2 to 3?" Let them run `offset-start-trap`.
- **Taking away the sum up to L.** Ask: "Is position L inside the range?" Let them run `far-positions`.
- **Forgetting to reduce.** Ask: "What is the largest answer you may return?" Let them run `no-modulo-trap`.
- **A negative difference.** Ask: "If both sums are reduced first, is the first one still the larger?" In C++, Java or JavaScript, let them run `near-modulus-pair`.
- **Sums in 32 bits.** Ask: "What does one copy of 100,000 values of about 10^9 add up to?" In C++ or Java, let them run `uniform-bulk`.

## Prerequisites

- Arrays and a single pass over them.
- Whole-number division and its remainder.
- What modulo means, and that sums can be reduced at the end.
