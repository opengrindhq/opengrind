## Pattern

Generate and test: build only the candidates that already pass one condition, in increasing order, and test the other.

## Key insight

A base 10 palindrome is fixed by its first half. So the palindromes can be built in order, one from each half, and only the base k test is left.

## Questions that lead there

1. Show `question`. Why does 6 fail when k is 4? Why does 17 fail?
2. How do you get the digits of a number in base k?
3. How would you find the first five with no cleverness at all? Show `scan`, then step through it.
4. In the last step, what do the crossed-out numbers have in common? Did their base 4 digits matter?
5. I give you the first half of a palindrome, 12. What can the whole number be? Show `half`, up to the four-digit number.
6. Which digit is used only once, and when?
7. We want the smallest numbers first. In what order should we go through the lengths and the halves? Now show the last stage.
8. What is left to test for each number we build? Show `walk`, then step through it.
9. When can we stop, and why can't a smaller one turn up later?
10. How many palindromes are there up to a number M, roughly?

## Traps

- **Repeating the middle digit.** For an odd length, the last digit of the half is used once. Copying the whole half every time turns half 1 into 11 and never builds 1. Let them run `example-1`: it returns 522709, not 66.
- **Building only odd lengths.** Then 55 is never tried. Let them run `example-1`: it returns 384, not 66.
- **Mixing the lengths.** Building the odd and the even palindrome from each half together puts 1221 before 252. Let them run `example-2`: it returns 1325, not 356.
- **Stopping the halves one short.** Then 9, 99 and 999 are never tried, but 9 is 1001 in base 2. Let them run `base-two-needs-nine`.
- **A total that is too small.** The sum can pass the 32-bit limit in C++ and Java. Let them run `base-two-full`.

## Prerequisites

- Taking a number apart with remainder and division, in any base.
- Checking whether a list of digits reads the same both ways.
