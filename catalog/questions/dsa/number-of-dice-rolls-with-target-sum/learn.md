## Pattern

Counting with dynamic programming: add one die at a time, and keep the number of ways to reach each total.

## Key insight

The last die shows one face, and the dice before it made the rest. So the ways to make a total are the sum of up to `k` neighbouring counts from the row with one die fewer. Neighbouring counts can be summed with one subtraction of prefix sums.

## Questions that lead there

1. Show `question`. If the first die shows 1, what must the second one show?
2. How would you count the ways with no cleverness at all? Show `every-roll`, then step through it.
3. Which question gets asked twice in that picture? Does it matter how the earlier dice got there?
4. What two numbers are enough to describe what is left to do?
5. Suppose you know every count for one die. How do you count the ways two dice total 5? Show `table`, then step through it.
6. Why is no roll counted twice when you add the blue boxes?
7. How many ways can no dice make a total of 0? What happens if you say none?
8. Move from one total to the next. Which blue boxes change?
9. How could you get the sum of a run of boxes without adding them one by one? Show `window`, then step through it.
10. The counts get huge. Where does the modulo go, and what can go wrong when you subtract?

## Traps

- **Counting faces from zero.** Ask what the lowest total two dice can show is. Let them run `two-dice-eight`.
- **Letting the window grow past the biggest face.** Ask which face takes a total of 1 to a total of 5 when the dice stop at 3. Let them run `example-4`.
- **Leaving out the modulo.** Ask what happens when the count passes the modulus. Let them run `no-mod-overflow`.
- **Going negative after the subtraction.** Outside Python, the remainder of a negative number is negative. Ask which of the two running totals is bigger once both are reduced. Let them run `negative-after-subtract`.
- **Trying every roll.** Ask how many rolls 30 dice with 30 faces have. Let them run `large-max`.

## Prerequisites

- Recursion, and remembering answers in a table.
- Prefix sums over an array.
- Taking a remainder after adding and subtracting.
