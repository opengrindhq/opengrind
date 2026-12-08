## Pattern

Repeat the string just enough times to be long enough, then check a count or two above that.

## Key insight

A match starts inside the first copy, so it never needs more than one copy past the fewest copies that are long enough. Only two counts can be the answer.

## Questions that lead there

1. How many copies of a make a joined string at least as long as b?
2. Can a match of b start near the end of one copy and finish in the next? What does that do to the count?
3. If b fits with k copies, does it still fit with k + 1? Does it fit with fewer copies than the long-enough count?
4. Where can a match start? Can it start after the first copy and still be a new case?
5. What is the smallest count you must check, and what is the largest you ever need?

## Traps

- **Stopping at the fewest copies that are long enough.** Ask: "What if the match starts near the end of one copy and crosses into the next?" Let them run `one-copy-trap`.
- **Trying only two copies.** Ask: "How many joins does b need when it is longer than two copies?" Let them run `two-copies-trap`.

## Prerequisites

- Substring search, and what it means for a match to cross a join.
- Rounding a division up.
