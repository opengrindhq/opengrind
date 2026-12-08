## Pattern

Note which items you have seen, then check what you noted at the end.

## Key insight

There are only twenty-six letters. Note each one as you read it. Once all twenty-six are noted, the answer is yes. The length of the text never decides it, because a repeated letter fills a slot without adding a new one.

## Questions that lead there

1. How many different letters must appear for a yes?
2. If a text has 26 characters, does that prove it is a pangram?
3. For a 26-character text with one letter repeated, which letter is missing?
4. What do you need to remember as you read each character?
5. Could you stop before the end of the text? When?

## Traps

- **Checking only the length.** Ask: "A 26-character text can repeat a letter. What is missing then?" Let them run `doubled-y`.
- **Reading only the front of the text.** Ask: "Must every character be read before the answer is known?" Let them run `noise-then-alphabet`.
- **Assuming the letters come in order.** Ask: "Does the alphabet have to appear from a to z in the text?" Let them run `reverse-alphabet`.

## Prerequisites

- Using a set, or an array of flags, to record what has been seen.
- Reading a string one character at a time.
