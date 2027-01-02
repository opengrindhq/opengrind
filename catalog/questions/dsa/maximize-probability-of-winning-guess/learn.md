## Pattern

A greedy choice: find the best option on each side, show nothing else can beat it, and compare the two.

## Key insight

A guess below the rival's number can only win draws below it, and the number just below wins all of them. The same holds above, so only two guesses matter.

## Questions that lead there

1. Show `question`. Every draw is equally likely. So what do you count to compare two guesses?
2. How would you find the best guess with no cleverness? Show `every-row`, then step through it.
3. What happens to the blue boxes as the guess gets closer to the rival's number? Why is the rival's own row empty?
4. How many checks is that when `n` is a billion?
5. Show `one-side` at its first stage. Who wins the draw halfway between the two numbers?
6. Move the guess next to the rival's number. Which draws did it gain, and did it lose any?
7. Can any lower guess win the rival's own draw, or one above it? Show the last stage.
8. So how many draws does the best lower guess win? And the best higher guess?
9. Show `two-rows`, then step through it. Which one do you return when the two counts are equal?
10. What if the rival's number is 1, or `n`? What if `n` is 1?

## Traps

- **Running to the far end.** Ask: "Who wins the draws between the two numbers?" Let them run `far-end-trap`.
- **Returning the higher number when the sides are equal.** Ask what the question says about ties between guesses. Let them run `middle-tie`.
- **Counting a draw at equal distance as a win.** Ask who wins when both are equally close. Counted that way, the rival's own number wins every draw. Let them run `example-1`.
- **Forgetting the range of one number.** Both counts are 0, and one less than the rival is 0, which isn't a legal guess. Let them run `one-cell`.

## Prerequisites

- Absolute difference as a distance on a number line.
- Counting the integers in a range without listing them.
