## Pattern

A state machine kept as flags: read once, and let what has been read decide what may come next.

## Key insight

Three facts and the character just before are enough to judge the next one: this part has a digit, a dot was read, an `e` was read. At `e` the digit fact is cleared, because the exponent needs a digit of its own.

## Questions that lead there

1. Show `question`. Which characters can a number contain, and what are its two parts?
2. Is the dot in `12.5` allowed? Is the dot in `2e1.`? What made the difference?
3. Where may a sign appear? What do you need to look at to decide?
4. What must be true before an `e` can come? And before a dot can?
5. So which facts are worth remembering as you read? Show `scan-a-number` at the start: why are two boxes crossed out already?
6. Step through `scan-a-number`. Before each step, ask which boxes will be crossed out next.
7. Every character of `5e` is allowed. Is it a number? Show `ends-too-soon`, then step through it.
8. What has to happen to the digit fact at `e`, and what should the last line return?
9. Show `refused`, then step through it. Which step crossed out the dot, and why can the scan stop there?

## Traps

- **Keeping the digit fact at the letter e.** Ask: "Whose digit is that?" Let them run `exponent-no-digits`.
- **Allowing a dot in the exponent.** The first dot can still be in the wrong part. Let them run `dot-after-exponent`.
- **Allowing a sign anywhere.** Let them run `minus-not-after-exponent`.
- **Returning true at the end.** Each character fits, but no digit was read. Let them run `lone-sign`.
- **Asking for a digit as the last character.** A dot may end a decimal. Let them run `trailing-dot`.
- **Trusting the language's float parser.** It takes some words too. Let them run `word-inf`.

## Prerequisites

- Reading a string one character at a time.
- True and false flags, and when to set one back.
