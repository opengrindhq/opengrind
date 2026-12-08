## Pattern

Counting. When order doesn't matter, reduce each word to its counts and compare what is left.

## Key insight

Rearranging letters makes positions irrelevant. Exchanging two letters everywhere moves counts between letters without changing them. What survives is the set of letters and the multiset of counts.

## Questions that lead there

1. If you may rearrange the letters freely, which facts about a word still matter?
2. When you exchange two letters everywhere, what happens to the number of times each one appears?
3. Could two words with different letters ever become close? Why or why not?
4. What does sorting the counts remove from the comparison?
5. Can the counts match while the letters don't?

## Traps

- **Matching letters without matching counts.** Ask: "How many a's does each word have?" Let them run `same-letters-different-counts`.
- **Matching counts without matching letters.** Ask: "Which letters does each word contain?" Let them run `same-counts-different-letters`.
- **Matching each letter's own count.** Ask: "What does exchanging two letters do to their counts?" Let them run `counts-swap-letters`.

## Prerequisites

- Counting items with a map or an array of 26 slots.
- Sets and multisets.
- Sorting a short list.
