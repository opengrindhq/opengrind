## Pattern

Read a number's digits from the right with remainder and division by 10, keeping the largest so far.

## Key insight

The largest digit is the same whichever end we start from. So start from the right, where the remainder gives the last digit and division removes it.

## Questions that lead there

1. Show `question`. What is the largest digit of each number, and what is the answer?
2. How would you get at the digits of a number in code, in the easiest way you know? Show `largest-character`, then step through it.
3. What does that way have to store?
4. What is left over when you divide 908 by 10? What does that tell you about its digits?
5. How do you remove the digit you have just read?
6. Does it matter that the digits come out from right to left? Show `peel-digits`, then step through it.
7. When is the loop finished? What is left of the number then?
8. You have a 4, a 9 and a 7. How do you make 497 without using text? Show `join-places`, then step through it.
9. What if the loop stopped as soon as 10 or less was left? Show `stop-too-soon`, then step through it.

## Traps

- **Stopping before the first digit is read.** Ask: "What does your loop do with a number that has one digit?" Let them run `single-digits`, then `max-in-middle`.
- **Keeping the largest digit of one number for the next.** Ask: "What does your variable hold when you start on the third number?" Let them run `example-1`.
- **Adding the three digits together.** Ask: "How big can a sum of three digits get, and how big is the answer?" Let them run `all-ones`.

## Prerequisites

- The remainder operator and integer division.
- Keeping the largest value seen in a loop.
