## Pattern

Read `target` from the front and cut it into pieces. Each piece is one walk through `source`, taking the letters that line up in order.

## Key insight

One walk through `source` can spell as much of `target` as its letters allow, in order. Taking the longest stretch each time is never worse, because a shorter leftover can always reuse the plan for a longer one.

## Questions that lead there

1. Can one subsequence of `source` spell all of `target`? How would one walk through `source` tell you?
2. If not, which letter of `target` does that one walk fail on?
3. Where should the next walk start in `target`, and where should it start in `source`?
4. Could a walk that stops earlier in `target` ever leave you with fewer walks to make later?
5. If every walk covers the longest stretch it can, how many walks does the whole of `target` need?

## Traps

- **Checking one walk only.** Ask: "Could the letters cba be read from abc in one left-to-right walk?" Let them run `reversed-trap`.
- **Dropping the last walk.** Ask whether a walk that finishes the target early still used a piece. Let them run `partial-last-pass`.

## Prerequisites

- Subsequences: deleting letters but keeping the order of the rest.
- Walking a string with an index, and moving two indexes at once.
