## Pattern

Settle the shorter answers first, with a set lookup, then build the longer one greedily.

## Key insight

One digit beats any two-digit number, so a digit in both lists wins, and the smallest such digit is the answer. With none, each list gives its smallest digit, and the smaller of the two goes in front.

## Questions that lead there

1. Show `question`. What must the number contain?
2. How would you find it with no cleverness? Show `every-pair`, then step through it.
3. What number do two different digits make? Which one goes in front, and why?
4. What happens when 6 meets 6? Why does that cell beat all the others?
5. So which numbers should you try before any two-digit number?
6. When does a single digit work? How can you check that quickly for each list?
7. In what order would you try the digits, so that you can stop at the first match? Show `shared-digit`, then step through it.
8. What if no digit is in both lists? Which digit would you take from each? Show `smallest-two`, then step through it.
9. What are the time and the space? Why can a set never hold more than nine digits?

## Traps

- **Going straight to the smallest digits.** Ask whether one digit could do the whole job. Let them run `shared-six-trap`: it builds 26, and the answer is 6.
- **Returning the first match met.** The lists come in any order. Let them run `shared-two-pick-smaller`: walking the first list meets 5 before 3.
- **Always putting the first list's digit in front.** Ask which list the front digit should come from. Let them run `tens-from-second`: it gives 32, and the answer is 23.

## Prerequisites

- Arrays, and finding the smallest value in one.
- A set, and why looking something up in it is fast.
- How a two-digit number is made from its digits.
