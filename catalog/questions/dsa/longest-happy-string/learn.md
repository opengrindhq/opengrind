## Pattern

A greedy choice at each step: add a letter from the biggest pile that is allowed.

## Key insight

Only the last two letters limit the next one. A blocked letter waits for one step, and the biggest of the other piles goes in and splits the run. The biggest pile is the hardest to use up, so it is spent whenever it is allowed.

## Questions that lead there

1. Show `question`. How many of these letters could one string hold?
2. Which letter would you add first, and why that one? Show `stop-early`, then step through it.
3. The rule stopped at two letters. Did the string really have to end there?
4. What do you need to know about the string so far to tell which letter must wait?
5. While one letter waits, which of the others should go in? Show `biggest-allowed`, then step through it.
6. After that one letter goes in, may the waiting letter be used again?
7. Why spend the biggest pile first, and not save it for later?
8. With one a and six c's, how many c's can go in? Show `left-over`, then step through it.
9. How many gaps does one a leave, and how many c's fit in each? So can any string be longer?

## Traps

- **Stopping at the blocked letter.** Ask what else could go in when the favorite letter can't. Let them run `switch-needed`.
- **Forbidding pairs.** Ask whether two equal letters in a row are allowed. Let them run `lone-pair`.
- **Taking letters in a fixed order.** Cycling a, b, c and skipping blocked or used-up letters spends the splitters too early. Ask what is left to split the c's at the end. Let them run `switch-needed`.

## Prerequisites

- Keeping a count for each letter and finding the largest.
- Building a string by appending.
- Looking at the last two characters of a string.
