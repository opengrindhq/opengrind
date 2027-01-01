## Pattern

Split the text into numbers, then find each number's digits from the last one by halving.

## Key insight

Put a number of dots in pairs. Pairs only add twos, so what is left over is the last binary digit. The pairs hold the other digits, so pair them in the same way.

## Questions that lead there

1. Show `question`. Which parts does the date have, and can each be handled alone?
2. What number does a month written `06` stand for? What happened to its zero?
3. What are the places in base 2 worth, from the right?
4. How would you write 6 by choosing places, the largest first? Show `try-places`, then step through it.
5. What had to be known before starting? What had to be cleaned up after?
6. Now put 6 dots in pairs. Can what is left over ever be 2? Show `pairing`, one group at a time.
7. Which digit did we find first, and where does it go?
8. When does the halving stop, and which digit is found last? Show `halve-parts`, then step through it.
9. So can a zero ever stand in front? Show `padded` once they have met the January case.

## Traps

- **Padding the month and the day to two digits.** Ask how many digits 1 has in base 2. Let them run `january-trap`, then show the picture of padding.
- **Joining the digits in the order they were found.** Ask what number 011 is in base 2. Let them run `example-4`.
- **Cutting zeros from the end as well.** Ask whether 110 and 11 are the same number in base 2. Let them run `example-4`.
- **Starting the list of places at 1024.** Ask for the largest year the input allows. Let them run `top-of-range`.
- **Stopping the loop at 1 instead of 0.** The first digit goes missing. Let them run `new-year-trap`.

## Prerequisites

- Splitting text and reading a piece of it as a number.
- Division with a remainder.
- What a place is worth in base 10.
