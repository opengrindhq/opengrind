## Pattern

A running count over one pass, keeping the highest value it reaches.

## Key insight

The depth at any point is the number of pairs open there. An opening parenthesis adds one and a closing one takes one away, so one number carries it along. The answer is that number's peak.

## Questions that lead there

1. Show `question`. Put your finger on the 7. Which pairs are open around it?
2. How would you work out the depth at one point, using only the characters before it?
3. Move on by one character. How much can the depth change, and which characters change it?
4. So what one number do you carry along? Show `count`, and step to the first closing parenthesis.
5. Before the next step: the inner pair just closed. Is anything still open?
6. Step on. The depth climbs again. When does the best change, and when does it stay?
7. Why is it enough to check the best at an opening parenthesis?
8. What if we set the count to zero at each closing parenthesis? Show `reset`, then step through it.
9. What comes back when the string has no parentheses?

## Traps

- **Counting every opening parenthesis.** Ask how many pairs are open around the 2 in `(1)+(2)+(3)`. Let them run `sibling-pairs`.
- **Setting the count to zero on a closing parenthesis.** Ask which pair that parenthesis closed, and which is still open. Let them run `close-then-deeper`.
- **Checking the best only after a closing parenthesis.** By then the depth has already dropped by one. Let them run `bare-pair`.
- **Forgetting a string with no parentheses.** The best must start at 0. Let them run `no-parens`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a best-so-far value in a loop.
