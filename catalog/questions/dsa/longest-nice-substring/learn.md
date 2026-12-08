## Pattern

Find one element that breaks the rule, cut the sequence there, and search each piece on its own.

## Key insight

A letter with no partner in the whole string can't sit inside any nice substring. It acts as a wall, and no answer can cross it.

## Questions that lead there

1. Can a substring contain a letter whose other case is missing from the whole string?
2. What does a missing partner do to the substrings around it?
3. After you cut at that letter, what is left to search on each side?
4. When two candidates have the same length, which one must you return?
5. What happens to the answer if the whole string has no broken letter?

## Traps

- **Ties in length.** Ask: "If two runs have the same length, which one starts first, and which one does your code keep?" Let them run `tie-trap`.
- **Mixed case is not enough.** Ask: "Does every letter in the run need its partner, or does the run only need some capitals and some small letters?" Let them run `mixed-case-trap`.
- **The last character.** Ask: "Can a run end on the final character of the string?" Let them run `trailing-pair-trap`.

## Prerequisites

- Substrings: taking a slice from a string and comparing its parts.
- Recursion on smaller inputs and combining the results.
- Sets, for checking whether a value is present.
