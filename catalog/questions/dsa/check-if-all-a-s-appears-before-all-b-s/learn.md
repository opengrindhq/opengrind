## Pattern

One pass over the word that keeps a single fact about the letters seen so far.

## Key insight

Only an a that comes after a b breaks the order. One flag that remembers whether a b has appeared is enough to catch that.

## Questions that lead there

1. Which letters would break the order, and which ones are harmless?
2. Once you have seen one b, which letters after it matter?
3. Do you need to remember every letter, or only one fact about them?
4. How many pairs would the brute force check for 100 letters?
5. Can one flag stand in for all of those pairs?

## Traps

- **Only looking at the ends.** Ask: "What if a b sits in the middle?" Let them run `ends-look-right`.
- **Counting on a b being there.** Ask what the search returns when there is no b at all. Let them run `all-a`.
- **Stopping at the first repeated letter.** Ask whether the word aabbaabb has an a after a b. Let them run `interleaved-blocks`.

## Prerequisites

- Reading a string one letter at a time.
- Keeping one flag or counter while you scan.
