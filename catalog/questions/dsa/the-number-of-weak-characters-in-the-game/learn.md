## Pattern

Ordering the items by one value, then sweeping with a running best value for the other.

## Key insight

Once the characters are ordered by attack, a character can only be beaten by characters that come after it. So one walk from the top, remembering the best defense so far, answers for every character. The order of equal attacks matters: a rival with the same attack must never count as a win.

## Questions that lead there

1. Pick one character. Who could beat it, and on which values?
2. If you compare each character with every other one, how many comparisons is that for 100,000 characters?
3. Could you check the characters in an order where the ones that can beat a character are already seen?
4. What single number about the seen characters tells you whether the current one is beaten?
5. What must be true about characters with the same attack so they don't count as wins?

## Traps

- **Treating a tie in attack as a win.** Ask whether a character with the same attack can beat another. Let them run `equal-attack-pair`.
- **Treating a tie in defense as a win.** The rule says strictly greater on both. Let them run `equal-defense-pair`.
- **Comparing with every character.** Correct, but slow at 100,000 characters. Ask how many pairs there are, and let them time it on `max-staircase`.

## Prerequisites

- Sorting a list of pairs by one value, with a second value as the tie-breaker.
- Keeping a running maximum while walking a list.
- Strict and non-strict comparisons, and what a tie means in a rule.
