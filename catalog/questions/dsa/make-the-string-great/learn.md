## Pattern

Keep the letters you have decided to keep on a stack, and compare each new letter only with the top.

## Key insight

A removal can bring new neighbours together, and only the letter on top of what you have kept can pair with the next letter. So once a letter is removed, the one beneath it is the next to compare. A single stack handles every chain of removals in one pass.

## Questions that lead there

1. Take a short string and remove one bad pair. Which two letters are next to each other now?
2. Can that new pair be bad too? What would you have to do next?
3. When a new letter arrives, which of the letters you already kept can it pair with?
4. After a pair is removed, what should the next comparison be?
5. What do you need to store to make that comparison without rescanning?

## Traps

- **Stopping after one pass.** Ask: "After you remove the middle pair, what neighbours appear?" Let them run `nested-pairs`.
- **Treating equal letters as a pair.** Ask: "Is aa a bad pair under the rules?" Let them run `same-case-pair`.

## Prerequisites

- Strings and iterating over their letters.
- Stacks: push, pop and reading the top.
- Upper and lower case letters and how to compare them.
