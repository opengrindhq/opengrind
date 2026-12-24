## Pattern

Compare two strings position by position, then decide what a single swap can explain.

## Key insight

A swap changes only the two positions it picks. So the positions where the strings differ name the only swap worth checking, and its two letters must cross over. If the strings are already equal, the swap must pick two equal letters, so some letter must appear twice.

## Questions that lead there

1. Show `question`. How would you check every possible swap? What would that cost for 20,000 letters?
2. How many positions of `s` can one swap change? What happens to all the others?
3. So which positions must the swap pick when `s` and `goal` differ? Show `crossing`, then step through it.
4. At the last step, where does each letter go? What must `goal` hold there?
5. Two other strings also differ at two positions. Is that enough? Show `no-crossing`, then step through it.
6. What if three positions differ? Show `too-many`, and ask why the last position is never read.
7. Can one swap mend exactly one difference? What does swapping two equal letters change?
8. Now `s` and `goal` are equal, and you still have to swap. Which swap leaves `s` as it is? Show `same-letter`, then step through it.
9. What if no letter comes back? Show `all-different`.

## Traps

- **Equal strings with every letter different.** Ask which swap would leave the string as it is. Let them run `equal-distinct-trap`.
- **Two differences that don't cross.** Ask where each letter lands after the swap, and what goal holds there. Let them run `unmatched-pair-trap`.
- **Checking only that the first letter fits.** The letter from the first position can fit while the other doesn't. Let them run `half-cross`.
- **Checking only that both strings hold the same letters.** Ask how many positions one swap can change. Let them run `four-differ`.

## Prerequisites

- Comparing two strings position by position.
- A set, and asking whether something is in it.
