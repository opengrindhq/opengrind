## Pattern

A rule that looks back a fixed number of terms. Keep only the terms the rule still needs.

## Key insight

Each term depends only on the three terms before it. Once a term has been used for the next one, it is never needed again, so three running values are enough.

## Questions that lead there

1. Write the first six terms by hand. Which earlier terms does term 6 use?
2. If you write the rule as a recursive call, how many calls does term 30 make in total?
3. Which calls repeat work that was already done?
4. After a step, which of the old values can you still need?
5. So how many values must you hold while you move forward?

## Traps

- **Two terms instead of three.** Ask which three terms term 4 adds together. Let them run `four-index`.
- **Recursion with no saved work.** Ask how many calls term 30 makes. Let them run `thirty-index`.
- **Off by one at the end.** Ask which value the loop leaves in the first slot after n steps. Let them run `three-index`.

## Prerequisites

- Recursion and what a base case is.
- A loop that updates a few variables together.
