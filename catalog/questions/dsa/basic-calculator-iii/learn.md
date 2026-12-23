## Pattern

Two stacks and one pass: numbers wait on one, operators on the other, until it is safe to apply them.

## Key insight

An operator can be applied once nothing that comes later can claim its right side. That moment comes when an operator that binds no tighter arrives, when its bracket ends, or when the string ends.

## Questions that lead there

1. Show `question`. Which part has to be worked out first, and which operator waits longest?
2. How would you do it by hand, one innermost bracket at a time? How many times might you read the string?
3. In `2+3*4`, you have read `2+3`. Can you add them yet? What would you need to see first?
4. So where do the 2, the `+` and the 3 stay while you read on? Show `waits`, then step through it up to the `*`.
5. The string has ended with two operators waiting. Which one goes first, and why is it on top?
6. What if a new operator always applied the one before it? Show `too-soon`, then step through it.
7. In `9/2*3`, may the `/` be applied when the `*` arrives? Show `same-rank`. So what exactly does a new operator check?
8. When is a bracket finished? How do you know which waiting operators belong to it? Show `bracket`.
9. What if another bracket opens before the first one ends? Show `nested`, then step through it.
10. How often does one operator go on the stack, and how often does it come off?

## Traps

- **Ignoring rank.** Ask which operator has the first claim on the 3 in `2+3*4`. Let them run `mixed-precedence`.
- **Rounding division down.** Ask: "What is `(1-4)/2`, rounding toward zero?" Let them run `negative-division-trap`.
- **Making equal ranks wait.** Applying only strictly higher ranks makes a chain of minuses go from right to left. Let them run `chain-of-minus`.
- **Going past the open bracket.** An operator inside a bracket must stop at the `(`. Let them run `example-3`.
- **Forgetting the end.** Operators can still be waiting when the string ends. Let them run `all-plus`.

## Prerequisites

- Reading a string one character at a time, and building a number from its digits.
- A stack: adding and taking only at the top.
