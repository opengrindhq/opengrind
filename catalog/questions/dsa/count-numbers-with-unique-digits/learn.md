## Pattern

Count by structure: fix the length, count the choices at each place, then multiply.

## Key insight

How many digits are still free at a place depends only on how many came before, not on which ones. So the choices multiply: 9 for the first place (not 0), 9 for the second (0 is allowed now), then one fewer each time.

## Questions that lead there

1. Show `question`. Which of these numbers count, and why?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers is that for n = 8?
4. Look at the crossed-out numbers. How many does each row from 10 on lose, and why always that many?
5. So how could you count all the two-digit numbers in one go? Show `by-length`, then step through it.
6. Now build a longer number. How many digits can the first place hold? Can it be 0?
7. Say the first digit is 4. How many are left for the second place? Would another first digit change that?
8. What about the third place? Show `places`, then step through it.
9. How do you get from the count for one length to the count for the next?
10. What should the total start at, and why?

## Traps

- **Letting the first digit be zero.** Ask: "Is 05 a two-digit number, or is it just 5?" Let them run `two-digits`: the count comes out ten too high.
- **Losing zero.** Ask: "When n is 0, which numbers are in range?" Let them run `zero-only`.
- **Checking only neighbours.** Ask: "Does 121 repeat a digit?" Let them run `four-digits`.

## Prerequisites

- Multiplying counts of choices, when each choice leaves the same number for the next.
- Loops over ranges, and turning a number into its digits.
