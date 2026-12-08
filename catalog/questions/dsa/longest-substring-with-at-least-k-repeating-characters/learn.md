## Pattern

Split on the bad element. A letter that is too rare rules out every substring that contains it, so cut there and solve each piece the same way.

## Key insight

A letter that appears fewer than k times in the whole string can't appear in any valid substring. So every valid substring lies between two of those letters, and each stretch is the same problem again, with fewer letter types to worry about.

## Questions that lead there

1. How many substrings does a string of 10,000 letters have? Can you check each one?
2. If a letter is rare in the whole string, can a valid substring contain it?
3. What happens to the rest of the string once you cut out that letter?
4. Inside a stretch, which letter counts should you check again?
5. When can a stretch be returned as it is?

## Traps

- **Using counts from the whole string.** Ask: "Does a letter that is common overall stay common inside a short run?" Let them run `global-trap`.
- **Looking at one cut only.** Ask what happens to the pieces after the first cut. Let them run `split-once-trap`.
- **Requiring more than k.** Ask whether exactly k occurrences is allowed. Let them run `strict-trap`.

## Prerequisites

- Counting letters with an array or a map.
- Strings as sequences of characters, and substrings as runs inside them.
