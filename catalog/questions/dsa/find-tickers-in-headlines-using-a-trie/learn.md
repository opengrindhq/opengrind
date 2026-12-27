## Pattern

Search a text for many names at once: put the names in a trie, then walk down it from every position of the text.

## Key insight

Names that begin alike read the same characters, so one walk can check them all. The walk collects every name end it passes, and stops as soon as no name can continue.

## Questions that lead there

1. Show `question`. Where in the headline can a name begin? Can one name sit inside another?
2. How would you check just one name? Show `every-start`, then step through its first row.
3. Take the next step. Which letters were just read a second time?
4. Step through the rest. How many pairs of a name and a start is that for 10,000 names and 100,000 characters?
5. How could you store `ION` and `IONIC` so their shared letters are kept once? Show `build`, then step through it.
6. In the finished tree, how do you know that `ION` is a whole name, and `IO` is not?
7. Stand at the first letter of the headline and at the top of the tree. Show `walk` up to the first ticker found. Should the walk stop here?
8. Step on until the first walk ends. Where should the next walk begin, and why not after the last letter read?
9. Step through the rest of `walk`. At start 1, how many letters did it take to rule out all four names?
10. How long can one walk be, at most? What does that make the whole cost?

## Traps

- **Stopping at the first name found.** A longer name can go on from there. Ask: "Is anything below this node?" Let them run `dot-prefix-trap`.
- **Jumping past a match.** The next walk begins one character later, not after the letters just read. Let them run `overlap-names`.
- **Listing a ticker twice.** Two names can share one. Let them run `shared-ticker`.
- **Matching whole words only.** A name inside a longer word counts. Let them run `inside-word`.
- **Ignoring case.** `case-mismatch` has the right letters in the wrong case.
- **Tidying the spaces.** Two spaces don't match one. Let them run `whitespace-gap`.
- **Copying the same tickers again and again.** Hundreds of companies can share a name that matches at every start. Ask how often one name end needs collecting, then let them run `all-a-names`.

## Prerequisites

- Substrings, and comparing two strings one character at a time.
- Maps from a key to a value, to hold the characters that come next.
- Trees, and reading a word along the path from the root.
