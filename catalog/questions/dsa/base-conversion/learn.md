## Pattern

Reading a number from a string, one character at a time, with a check on each character.

## Key insight

Each new character multiplies the running total by the base and adds its value. A character whose value is not below the base makes the whole string invalid, so the answer is -1. For a string that can be read, the total never shrinks, so one pass is enough.

## Questions that lead there

1. Which characters can appear in base 8? Is 9 one of them?
2. How would you turn 12 in base 10 into the number twelve, one character at a time?
3. Reading 1A3 from the left, what does the running total hold after each character?
4. Can the running total ever go back down?
5. Is a digit equal to the base allowed? Why or why not?
6. Which check can you make the moment you read each character?

## Traps

- **Checking only letters.** Ask: is a digit like 9 always valid? Let them run `digit-too-big`.
- **Skipping the check.** Ask: can the letter F be read in base 10? Let them run `letter-too-big`.
- **Allowing a digit equal to the base.** Ask: in base 2, can the digit 2 ever be written? Let them run `digit-equal-base`.
- **Base 1.** Ask: which digits are below 1? Let them run `base-one-one`.

## Prerequisites

- Reading a string one character at a time.
- Turning a character into its value, such as A into 10.
