## Pattern

Trial division: test small candidates up to the square root, and take each divisor's partner with it.

## Key insight

If `d` divides `num`, so does `num ÷ d`. The smaller of the two is at most the square root, so testing up to there finds both.

## Questions that lead there

1. Show `question`. Which numbers do we add up, and why is 16 itself not one of them?
2. How would you find the divisors with no cleverness at all? How many numbers would you test for 16?
3. How many tests is that for a number near 100,000,000?
4. You find that 2 divides 16. What other divisor do you know now, without testing it? Show `partners`, the pairs only.
5. As the divisor grows, what happens to its partner? Show the middle.
6. What comes after the middle? Show the last stage of `partners`.
7. So how far up do you have to test? Could both numbers of a pair be larger than that?
8. Show `close-in`, then step through it. Before each step, ask which numbers it will settle.
9. In the last step, why is 4 added only once?
10. Why does the total start at 1, and what does that mean when `num` is 1?

## Traps

- **Counting the number itself.** Ask: "What is the partner of 1? Should it count?" Let them run `perfect-8128`.
- **Adding only the small divisor.** Ask what else divides the number when a small one does. Let them run `perfect-8128`.
- **Adding a square root twice.** Ask what the partner of 4 is for 16. Let them work out the total for `square-16`: 15, not 19. The answer is false either way, so the test alone won't show the slip.
- **Calling 1 perfect.** Ask which smaller divisors 1 has. Let them run `one`.

## Prerequisites

- Loops and the remainder operator.
- What a square root is.
