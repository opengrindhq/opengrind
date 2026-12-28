## Pattern

Add up a table of pairs by columns instead of by rows. In one place, a count of each digit tells how many pairs differ.

## Key insight

Two numbers agree in a place only when they show the same digit there. Set every number against every number: `c` numbers that share a digit agree in `c × c` cells. The other cells differ, and hold each pair twice. So `(n × n − same) / 2` pairs differ in that place, and no pair is ever compared.

## Questions that lead there

1. Show `question`. In which places do 25 and 75 differ, and what is their digit difference?
2. How would you get the total with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 numbers?
4. The answer is the number of orange cells. We counted them by rows. What other way is there to count a table?
5. Show `one-place` with its first column. Looking at the tens digits only, when do two numbers agree?
6. Set every number against every number. If two numbers share a digit, in how many cells do they agree? Now show the cells that agree.
7. What is true of all the other cells, and how often does each pair appear among them? Now show the cells that differ.
8. What did you need to know about the numbers to work that out?
9. If every number shows the same digit in some place, how many pairs differ there? Show `place-by-place`, then step through it.
10. How large can `n × n` get, and does it fit in 32 bits?

## Traps

- **Reading the units digit for every place.** Ask: "Which digit does the second pass read?" Let them run `tens-place-matters`.
- **Counting each pair twice.** The square holds both orders of a pair. Ask how many pairs two numbers make, and let them run `two-differ-last`.
- **Keeping the counts from the place before.** Each place starts with ten zeros. Ask what the counts should add up to, and let them run `three-digits`.
- **A total that is too big for 32 bits.** Ask for the size of the square with 100,000 numbers. In C++ or Java, let them run `random-nine-digit`.

## Prerequisites

- Reading one digit of a number with division and remainder.
- Counting how often each value appears, in an array of ten counts.
- Counting the pairs in a list.
