## Pattern

Read an expression once and split it into terms. Only the newest term stays open, until a plus or minus ends it.

## Key insight

A times or divide changes only the term it stands in. Once a plus or minus starts a new term, nothing can reach the old one. So the finished terms can be added into one total, and only the open term is kept apart.

## Questions that lead there

1. Show `question`. Which operator has to be done first, and what happens to the fraction?
2. What does a plain left-to-right calculator give for `2+3*4`? Show `left-to-right`, then step through it. Where did it go wrong?
3. When the `*` arrives, which part of what you have read does it change? Which part does it leave alone?
4. So where would you cut `14-9*2/4+3` into parts that you can simply add up? Which sign goes with each part?
5. You have read `14-9`. Can the 9 still change? Can the 14?
6. When do you know that a number is complete, so its operator can be applied?
7. What would you do with each part while you read on? Show `terms`, then step through it.
8. Which values on that stack can still change? So what are the others waiting for?
9. How little could you keep instead? Show `total-and-term`, then step through it.
10. The string ends. What is still not in the total?

## Traps

- **Strictly left to right.** Ask which operator has the first claim on the 3 in `2+3*4`. Let them run `precedence-trap`.
- **Keeping the fraction.** It is dropped before the next times. Let them run `division-trap`.
- **Rounding a negative quotient down.** Ask: "What is -18 / 4, rounded toward zero?" Let them run `negative-quotient-trap`.
- **Losing the sign.** A minus belongs to the term after it, through every times and divide. Let them run `negative-midway`.
- **Forgetting the end.** The last number and the open term still have to go in. Let them run `single-digit`.

## Prerequisites

- Reading a string one character at a time, and building a number from its digits.
- A stack: adding and taking only at the top.
- Integer division, and what it does with a negative number.
