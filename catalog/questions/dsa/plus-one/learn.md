## Pattern

Adding by hand on a list of digits: work from the right, and pass a carry to the left while a place is full.

## Key insight

Adding one changes the last digit, and stops there unless that digit is nine. A nine becomes zero and passes a one to the digit on its left. The first digit below nine takes the one and ends the walk.

## Questions that lead there

1. Show `question`. What number is this, and what is one more? Which digits changed?
2. Could you turn the list into one number and add one? What happens to a 64-bit integer when the list has 100 digits?
3. On paper, which digit do you start with, and why?
4. Show `walk`, and stop at its start. The last digit is nine. What is nine plus one, and does it fit in one place?
5. What do you write there, and what must happen to the digit on the left? Step once to check.
6. The next digit is nine too. Is the rule any different for it?
7. Step to the end. Why can the walk stop at the 6? What would happen to digits further left?
8. What if no digit can take the one? Show `new-place`, then step through it.
9. How does the code know, after the loop, that every digit was nine?

## Traps

- **Leaving out the new first digit.** Ask how many digits the answer has when every digit is nine. Let them run `all-nines`.
- **Passing the one along only once.** Ask what happens when the digit on the left is nine too. Let them run `carry-chain`.
- **Adding to the digits after the walk should stop.** Ask what ends the walk. Let them run `zero-then-nines`: the 0 takes the one, and the 5 stays.

## Prerequisites

- Reading and changing a list by position, from the last item to the first.
- Place value: ten in one place is worth one in the next place to the left.
