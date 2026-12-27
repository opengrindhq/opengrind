## Pattern

A greedy choice on the digit sum: take out as little as possible to make it divide by three, then write the rest largest first.

## Key insight

A number leaves the same remainder as its digit sum, whatever the order. So choosing the digits and ordering them are two separate steps.

## Questions that lead there

1. Show `question`. What makes one number larger than another: its length, or its first digit?
2. How many choices of digits are there to try? What about 10,000 digits?
3. Does changing the order of the digits change what the number leaves when divided by three? Show `place-values`, one part at a time.
4. The digits add up to 20. What must the digits you take out leave?
5. Would you rather take out one digit or two? Show `which-drop` up to one digit out.
6. Three different digits would each fix it alone. Which one do you want to lose? Now show the largest.
7. How would you find that digit quickly in a list of 10,000? Show `one-out`, then step through it.
8. What if no single digit leaves the right amount? Show `two-out`, then step through it.
9. Can it happen that there aren't two digits to take out either? Ask where the leftover came from.
10. What should the code return when only zeros stay, and when nothing stays? Show `only-zeros`.

## Traps

- **Giving up when no single digit fixes it.** Ask: "Could two digits leave that amount together?" Let them run `two-drop-needed`.
- **Taking out two digits when one would do.** Ask how many digits each choice keeps. Let them run `example-4`.
- **Taking out the first digit that fits, not the smallest.** Ask which of the digits that fit costs least. Let them run `one-drop-fix`.
- **Writing a row of zeros.** Ask what number 000 is. Let them run `all-zeros`.
- **Returning a zero when nothing is left.** No digit kept is different from only zeros kept. Let them run `single-no-answer`.

## Prerequisites

- Remainders, and that they add up: a sum leaves what its parts' remainders leave.
- Counting values into a small array.
