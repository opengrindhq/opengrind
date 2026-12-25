## Pattern

Writing a number in another base, one digit at a time, last digit first.

## Key insight

Make full packs of 7. What is left over is the last digit, because the packs only add sevens. The number of packs holds all the other digits, so pack it the same way until nothing is left.

## Questions that lead there

1. Show `question`. Why is 7 written `10`? What comes after `16`?
2. You could count up in base 7 until you reach the number. How many steps is that for ten million?
3. Put 50 dots in rows of 7. How many full rows are there, and how many dots are left over?
4. Could the full rows ever change the last digit? Why not?
5. Now you have 7 rows. How would you write that count in base 7?
6. Show `packs-of-seven`, then step through it. Before each step, ask what is left over. Why is the 0 written down?
7. The digits of 49 are found as 0, 0, 1. What must happen before you return them?
8. Show `sign-aside`. Which digits do -15 and 15 share? Where does the sign go?
9. What does your loop write for zero?
10. Show `seven-is-a-pack`. Ask what this version will write for the 7 rows, and what is wrong with it.

## Traps

- **Forgetting the sign.** Ask what the answer should look like for a negative number. Let them run `negative-one`: the answer is -1, not 1.
- **Stopping while 7 remain.** Ask whether 7 is a base 7 digit. Let them run `seven-tail-trap`: it gives 71, not 101.
- **Returning the digits in the order found.** Ask where the first digit found belongs. Let them run `example-1`: it gives 001, not 100.
- **Nothing for zero.** Ask how many times the loop runs when the number is 0. Let them run `example-3`.

## Prerequisites

- Division with a remainder.
- Place value: what each digit of a number is worth.
- Building a string from characters.
