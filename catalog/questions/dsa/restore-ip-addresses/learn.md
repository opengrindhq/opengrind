## Pattern

Fill the parts from left to right. Each part has a few choices, and a choice that breaks a rule is dropped before the search goes any further.

## Key insight

Each part is one to three digits long, so every step has at most three choices. Checking a part as soon as it is placed means a bad choice never grows into a full wrong address.

## Questions that lead there

1. How many dots go in, and how many parts does that make?
2. How long can one part be? How many choices does the first part have?
3. Once the first part is fixed, what is left to split? Does the same question apply again?
4. When can you stop going deeper down one choice?
5. What do you need to remember about the parts so far, and what can you forget?

## Traps

- **Leading zeros.** A part like 01 is never valid, even though its value is small. Let them run `leading-zero-trap`.
- **Values over 255.** Ask what the largest value one part can hold. Let them run `above-max-value`.
- **Too few digits.** Ask what happens when there are not enough digits for four parts. Let them run `one-digit`.
- **Stopping at four parts.** Ask whether the digits must all be used. Let them run `typical-seven`.

## Prerequisites

- Recursion, and undoing a choice after the recursive call returns.
- Strings: taking a slice, and reading one digit at a time.
