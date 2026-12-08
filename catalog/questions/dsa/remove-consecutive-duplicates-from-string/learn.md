## Pattern

One pass that keeps a running answer and decides each letter by looking only at the last one kept.

## Key insight

Equal letters that touch form a run. A run should shrink to one letter, so you only need to know whether the new letter matches the last one you kept. Letters further back never matter for that choice.

## Questions that lead there

1. Which letters in `aabbbcdd` would you delete, and why those?
2. Does a letter ever need to be compared with a letter that is not next to it?
3. What do you need to remember about the answer so far?
4. If the new letter matches what you remembered, what should you do with it?
5. Could you write the answer out one letter at a time and never look back?

## Traps

- **Comparing with letters far back.** Ask whether the two b in abab touch each other. Let them run `global-trap`.
- **Cancelling pairs.** Ask whether a run of two should disappear. Let them run `pairs-cancel`.
- **Ignoring case.** Ask whether a and A are the same letter here. Let them run `case-trap`.

## Prerequisites

- Looping over a string one character at a time.
- Building a result with a list or a string builder.
