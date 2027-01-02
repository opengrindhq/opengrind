## Pattern

Frequency counting: replace each word by how often each letter appears, then try every pair of letters.

## Key insight

A swap is decided by two letters, not two positions. When the letters differ, a letter is gone only if its word had one copy, and new only if the other word had none.

## Questions that lead there

1. Show `question`. How many distinct letters does each word have now?
2. How would you answer this with no cleverness at all? Show `every-position`, then step through it.
3. Look at the two columns for `d`. Why are their counts the same?
4. So what decides the result of a swap: the positions, or something else? How many different swaps are left to try?
5. A letter leaves its word. When does the word's distinct count drop, and when does it stay?
6. A letter joins a word. When does the count rise?
7. What would you store about each word to answer both without rebuilding it? Show `letter-pairs`, then step through it. Before each step, ask for the two new counts.
8. What happens when the two letters are the same?
9. What goes wrong if we take one away every time a letter leaves? Show `copy-stays`, then step through it.
10. How much work is that for two words of 100,000 letters?

## Traps

- **Taking one away for every letter that leaves.** Ask: "Is there another copy in the word?" Let them run `lone-letter-trap`.
- **Using the same sum when both letters are equal.** Nothing changes then, but the sum may take one away. Let them run `shared-letter-trap`.
- **Skipping equal letters altogether.** That swap is a legal move, and it may be the only one. Let them run `same-letter`.
- **Returning true because the words already match.** One move must still be made, and it can break the match. Let them run `repeated-run`.
- **Adding one for every letter that joins.** The word may already have that letter. Let them run `example-3`.

## Prerequisites

- Counting how often each letter appears in a string.
- Nested loops, and why a loop over 26 letters is constant work.
