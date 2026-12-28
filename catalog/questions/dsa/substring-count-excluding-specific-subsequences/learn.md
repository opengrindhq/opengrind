## Pattern

Fix the start and scan right, matching `t` greedily. Where the scan completes `t` gives the count for that start in one subtraction.

## Key insight

Once the letters read from a start contain `t`, every longer substring from that start contains it too. So only the first place where `t` is complete matters, and the substrings that stop before it are the good ones.

## Questions that lead there

1. Show `question`. Does the whole of `s` contain `t`? Which letters show it?
2. How would you count with no cleverness at all? Show `every-substring`, then step through it.
3. How many letters does that read, roughly, for a string of 2,000?
4. Look along one row. Once a cell is red, why does the row stay red?
5. Two neighbours in a row differ by one letter. What do you need to remember from the shorter one to settle the longer one?
6. You need an `a` and you read one. Is there any reason to wait for a later `a`?
7. When can the scan from one start stop? Show `one-scan`, then step through it.
8. A scan from start 2 completes `t` at place 4. How many substrings from start 2 are good?
9. What should `end` be when `t` is never complete? Show `row-sums`, then step through it.

## Traps

- **Looking for t as one unbroken run.** Ask whether other letters may sit between the letters of t. Let them run `gapped-pair-trap`.
- **Ignoring the order.** Having all the letters isn't enough. Ask whether the string ba contains ab. Let them run `reversed-pair`.
- **Counting the substring that completes t.** Ask whether the one that stops exactly at the end place is good. Let them run `whole-match`.
- **Adding nothing when t is never complete.** Then every substring from that start is good. Let them run `example-3`.

## Prerequisites

- Checking whether one string is a subsequence of another.
- Counting the places from `a` up to but not including `b`: there are `b - a`.
