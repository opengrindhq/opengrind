## Pattern

Binary search on the answer: pick a limit, count the magical numbers up to it, and rule out every limit on one side.

## Key insight

The count up to any limit takes three divisions, and it never drops as the limit grows. So the nth magical number is the smallest limit whose count reaches n. The remainder is taken once, at the end.

## Questions that lead there

1. Show `question`. Which numbers are blue, and why is 6 there only once?
2. With no cleverness at all, how would you find the blue number in place n? Show `test-each`, then step through it.
3. Which of those tests were wasted? Could you go straight from one multiple to the next?
4. You know the next multiple of 2 and the next multiple of 3. Which one is the next magical number? Show `merge`, then step through it.
5. What happens at 6, where both rows have the same number?
6. How many steps is that when n is a billion?
7. How many multiples of 2 are there up to 12? Can you say it without listing them?
8. Do the same for 3, and add. Show `one-count` up to the multiples of each number. Which numbers were counted twice?
9. How would you repair the count? Show the last stage of `one-count`.
10. The numbers 4 and 6 both divide 12. Is that the same as their product?
11. Raise the limit by one. Can the count go down? Show `count-grows`, one stage at a time.
12. You count at one limit and there are enough. Which limits are settled? What if there are too few?
13. Name a limit that surely has n magical numbers. What do the multiples of the smaller number tell you?
14. Which limit should you try first? Show `halve-limits`, then step through it.
15. When should you take the remainder, and why not sooner?

## Traps

- **Counting shared multiples twice.** Ask which numbers up to 6 are in both rows. Let them run `overlap-counts`.
- **Using the product of a and b.** Ask for the first number that both 12 and 18 divide. Let them run `common-factor`.
- **Stopping when the count equals n.** Ask whether the limit they stopped at is magical. Let them run `third-of-four-and-six`.
- **Capping the search at a billion.** Ask how large the answer can get when a and b are big. Let them run `answer-past-a-billion`.
- **Taking the remainder of the top limit before searching.** Ask whether the answer is still inside the range. Let them run `wrap-the-modulus`.
- **Walking or merging one step at a time.** Ask how many steps that takes when n is near a billion. Let them run `dense-large`.

## Prerequisites

- Integer division, and what it says about multiples.
- The least common multiple of two numbers, from their greatest common divisor.
- Binary search on a sorted list.
