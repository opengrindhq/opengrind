## Pattern

One pass with a running total: each answer comes from the one before it, not from a fresh count.

## Key insight

Closing one hour later changes only the hour that opens. A customer in it takes 1 off the penalty, and a quiet hour adds 1.

## Questions that lead there

1. Show `question`. If the shop closes at hour 3, which hours cost something?
2. What does it cost never to open at all?
3. How would you find the best hour with no cleverness? Show `every-closing-hour`, then step through it.
4. How many characters does that read for 100,000 hours?
5. Put two neighbouring rows side by side. Which hours differ? Show `one-hour-later`, its first part.
6. The hour that opens has a customer. What happens to the penalty? And if it is quiet? Show the second part.
7. So what do you need to know to get the next penalty? Show `one-pass`, then step through it.
8. The penalty went up at the first step. Can we stop there?
9. Two closing hours cost the same. Which one do we keep, and which comparison does that? Show `later-tie`, then step through it.

## Traps

- **Closing after the last customer.** Ask: "What do the quiet hours before that customer cost you?" Let them run `last-customer-trap`.
- **Taking the later hour on a tie.** Ask: "Which of the two hours does your comparison keep?" Let them run `tie-trap`.
- **Leaving out the last closing hour.** The shop may stay open for every hour, so there is one more closing hour than there are characters. Let them run `all-busy`.
- **Stopping when the penalty first rises.** Ask what a busy hour later on would do. Let them run `example-1`.

## Prerequisites

- Reading a string once from left to right, with a value carried along.
- Keeping the lowest value seen so far, and where it was.
