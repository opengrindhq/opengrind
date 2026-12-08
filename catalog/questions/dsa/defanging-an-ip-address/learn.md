## Pattern

Rewrite a text by changing one kind of character and leaving the rest alone.

## Key insight

Every dot changes in the same way, and nothing else changes. So a single replacement that covers all the dots is the whole job.

## Questions that lead there

1. How many dots does a valid address have?
2. What should a dot become, and do the digits change?
3. Which dots would a pattern that looks only at longer parts miss?
4. Could you copy the text and handle each dot as you reach it?
5. Which library call or loop replaces every occurrence at once?

## Traps

- **Skipping dots after one-digit parts.** Ask: "Does a part with one digit still need its dot wrapped?" Let them run `typical-address`.
- **Changing the digits.** Ask whether the numbers themselves should change. A quick check on `zero-middle` shows whether the zeros survive.

## Prerequisites

- Strings as sequences of characters.
- Replacing or copying characters in a string.
