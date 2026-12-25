## Pattern

One pass over the characters, judging each one alone and stopping at the first that breaks the rule.

## Key insight

The two answers need different proof. One bad character proves `false`, because no later character can repair it. Only reading every character proves `true`.

## Questions that lead there

1. Show `question`. Which characters are allowed, and does this string hold any other?
2. How would you check it by counting? How many characters does that read, whatever the string holds?
3. Say the first character is an allowed 1. What do you know about the whole string?
4. Now you read a 2. Can any later character change the answer?
5. So when can you return `false`? Show `stop`, then step through it. Which characters are never read?
6. When can you return `true`? Show `reach-end`, then step through it. Why does it have to wait for the last character?
7. This string starts with 0. Does the rule treat the first character differently?
8. What does stopping early save, and what does it not save, on a string that is binary?

## Traps

- **One allowed character taken as proof.** Ask: "Does one allowed character make the whole string binary?" Let them run `digit-two-mid`.
- **A zero in front rejected.** Ask what the statement says about the first character. Let them run `leading-zeros`.
- **The string converted to a number.** Ask: "What does your converter do with a space or a minus sign?" In Python, let them run `int(bits, 2)` on `trailing-space` and `negative-sign`.
- **Any digit allowed.** Ask: "Which digits does your check let through?" Let them run `digit-nine`.

## Prerequisites

- Looping over the characters of a string.
- Comparing a character with `'0'` or `'1'`, not with the number 0 or 1.
