## Pattern

One pass that keeps the best two values seen so far, and ignores anything that repeats the best.

## Key insight

Each new digit only has to be compared with the two best digits kept so far. A repeat of the best digit adds nothing, so only a different digit can move the second value.

## Questions that lead there

1. Which characters in the string can you skip?
2. What is the biggest digit? How could you find it while reading?
3. If you know the biggest, what is the next biggest different digit, and when could you update it?
4. What should happen to your second value when a digit equals the biggest?
5. What should the answer be when only one different digit appears?

## Traps

- **Counting repeats.** Ask: "If the string has 33, how many different digits is that?" Let them run `pair-same`.
- **Taking the second digit in reading order.** Ask: "Is the second digit you read the second largest?" Let them run `order-trap`.
- **Starting the second value at zero.** Ask: "What should a string with only the digit 9 return?" Let them run `single-digit`.

## Prerequisites

- Reading a string one character at a time.
- Telling digits apart from letters.
- Keeping a best-so-far value while scanning.
