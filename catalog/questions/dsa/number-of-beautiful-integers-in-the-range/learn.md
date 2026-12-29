## Pattern

Digit DP: choose a number's digits from the left, and store how many ways each kind of start can be finished.

## Key insight

Two starts with the same remainder and the same gap between even and odd digits are finished by exactly the same digits. So count the finishes once and reuse the count.

## Questions that lead there

1. Show `question`. Why does 14 count, but not 16 or 28?
2. How would you count them with no cleverness at all? Show `every-number`, then step through it.
3. How many numbers is that when the range runs from 1 to a billion?
4. Suppose you could count from 1 up to any limit. How would that give you the range? Show `take-off`.
5. Now build a number from its first digit. With k = 3, which last digits finish a number that starts with 1? And one that starts with 7? Show `same-ending`.
6. Why are they the same two digits? What do 1 and 7 have in common?
7. So what is worth storing, and under what key? Show `walk`, then step through it up to start 7.
8. Start 8 has the same remainder and gap as start 2. Can it use the stored count? Step on and see.
9. How do numbers shorter than the limit fit in? What should a zero in front do to the gap? Show `padded`.
10. How many counts can there be for a limit of 10 digits and k = 20?

## Traps

- **Counting zeros in front as even digits.** Then 5 looks like 05, one even digit and one odd. Let them run `short-range-trap`.
- **Using a stored count for a start that still matches the limit.** The count takes in numbers above the limit. Let them run `from-one`, where 87 slips in and the total is 14.
- **Taking off the count up to low itself.** That drops low when low is beautiful. Let them run `one-two-digit`.
- **Halving the digit count with integer division.** Three digits halve to one, so a number with one even digit and two odd ones looks balanced. Let them run `odd-length-only`.

## Prerequisites

- Recursion, and storing answers so they are worked out once.
- Remainders, and how a remainder changes when a digit is added at the end.
