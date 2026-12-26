## Pattern

Fold a sequence into one running value with XOR, building each element only when it is needed.

## Key insight

Each XOR needs only the result so far and the next value. The rule gives any value from its index, so a value can be built, folded in and forgotten.

## Questions that lead there

1. Show `question`. Which values does the array hold when n is 5 and start is 10?
2. What is the most direct way to get the answer? What does it keep in memory?
3. Take a running number and XOR a value into it. Which of its bits change, and which stay?
4. Once a value has been combined, does any later step need to see it again?
5. So what is the least you have to keep between two steps?
6. What should that number be before the first value, so that the first XOR gives the first value itself?
7. Show `fold`, then step through it. At each step, which bits does the value flip?
8. Step to the end. How do you know every value was folded in exactly once?

## Traps

- **Adding instead of XOR.** Ask: "What does adding 5 and 7 give, and what does XOR give?" Let them run `two-terms-add-trap`.
- **Stepping by 1.** Ask: "Which values does your loop build when start is 0?" Let them run `two-terms-zero-start`.
- **Starting the running number at start.** Ask: "Which value does your first pass fold in, and was it already there?" Let them run `one-term`.

## Prerequisites

- Numbers in binary, and XOR on two integers.
- A loop that builds each value from its index.
