## Pattern

Breadth-first search over remainders: grow a number one digit at a time, and keep only the first number that reaches each remainder.

## Key insight

Two numbers with the same remainder stay equal in remainder, whatever digits are added to both. So only the smaller one can lead to the smallest answer. There are only n remainders, so at most n numbers are ever extended.

## Questions that lead there

1. Show `question`. In what order would you try these numbers, so that the first hit is the smallest?
2. What is left over each time? Show `every-number`, then step through it.
3. How many numbers are there with up to 36 digits? What does that cost for n = 9999?
4. Look at the last step of `every-number` again. How many columns are there, and how many numbers went in?
5. 10 and 100 both leave 4. What happens if you add the same digit to both? Show `same-remainder`.
6. Could a second number in a column ever lead to the smallest answer?
7. So what do you keep, and which number do you extend next? Show `search`, then step through it.
8. Why does adding 0 before 1 keep the numbers in increasing order?
9. The code stores no numbers, only a digit and a link for each remainder. How do you get the answer from those? Show `read-back`, then step through it.
10. What if we extended the newest number first? Show `deep-first`, then step through it.

## Traps

- **Extending the newest number first.** Ask: "Does the first multiple you find have the fewest digits?" Let them run `twelve-trap`.
- **Adding 1 before 0.** Ask which of two numbers with the same length is made first. Let them run `max-prime`.
- **Starting at remainder 1 for every n.** Ask what 1 leaves when it is divided by 1. Let them run `example-3`.
- **Keeping the whole number in a 64-bit integer.** Ask how many digits the answer can have. Let them run `max-nines`.

## Prerequisites

- Division with a remainder, and the % operator.
- A queue: items join at the back and leave from the front.
- A hash map or an array that remembers what has been reached.
