## Pattern

Settling a string from its two ends inward: match the first letter with its last copy, count the letters crossed, take the pair off and repeat.

## Key insight

The two ends of a palindrome match, so the first letter needs a copy at the far end. Its last copy crosses the fewest letters to get there. Putting any other pair outside instead never saves a swap. A letter with no copy must take the centre, so it crosses half of the other letters left.

## Questions that lead there

1. Show `question`. Which two letters could you swap first, and what does the string become?
2. In a finished palindrome, what do you know about the first and last letters?
3. If the first letter stays where it is, which of its copies should go to the far end? How many swaps does each copy need?
4. Show `settle-ends` and take one step. Why is the number of blue letters the number of swaps?
5. Could a blue letter's pair go outside instead and save swaps? Try `abab` and `aabb` by hand.
6. Both ends now match. What is left to solve?
7. The next first letter has no copy. Where must it end up, and how many of the others does it cross? Take the next step.
8. Finish the steps. Which pairs cost nothing, and why?
9. What if the first letter has four copies? Show `nearest-copy`, then step through it.

## Traps

- **Taking the nearest copy.** Ask: "How far is that copy from the end it must reach?" Let them run `far-partner-trap`, then step through the picture of it.
- **Sending the letter without a copy to the far end.** Ask: "What would have to match it there?" Let them run `lone-letter-front`.
- **Moving that letter to the centre too early.** Later pairs could then have to cross it. Ask what changes if it waits until the others are arranged. It then crosses exactly half of them, whatever their order was.
- **Counting after the removal.** The string is shorter by then, so the count is wrong. Ask what the length was when the letter moved.

## Prerequisites

- What a palindrome is, and where its centre is when the length is odd.
- Moving one letter past its neighbours, one swap at a time.
- Finding and removing an item in a list, and what each costs.
