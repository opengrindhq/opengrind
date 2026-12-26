## Pattern

Divide by 3 again and again, and read what is left over at each step.

## Key insight

Every power of three except 1 is a multiple of 3. So what is left over when `n` is divided by 3 can only be covered by the power 1, and there is one of it. If 2 are left over, the answer is false. If not, divide by 3 and ask the same question about a smaller number.

## Questions that lead there

1. Which powers of three could be part of a sum for 10? If each is in or out, how many sets is that? (Show `every-set`, then step through it.)
2. Look at the numbers that stay white in `every-set`. Is there a set that makes 2? What about 8?
3. Which powers of three are multiples of 3, and which are not?
4. Put 10 dots in rows of three. One dot is left over. Which power can cover it? (Show `pack-in-threes` and step to the first line.)
5. The rows are now what we have to make. Which power is one row, and which are full blocks of rows? (Step `pack-in-threes` to the end.)
6. What if two are left over? Why can't a larger power help? (Show `two-left-over`.)
7. How many times can you divide ten million by 3 before nothing is left?

## Traps

- **Checking only the first step.** Ask: "Is what is left over the first time enough, or does a later step matter too?" Let them run `six-trap`, then show the picture with two rows left over.
- **Using a power twice.** Ask: "Can 2 be made if each power is used at most once?" Let them run `two-trap`.
- **Skipping the power equal to what is left.** When they work down from the largest power, ask: "What if n is itself a power of three?" Let them run `three`, then show the picture that skips the 3.

## Prerequisites

- Division with a remainder.
- Powers of a number, with 3 to the power 0 equal to 1.
