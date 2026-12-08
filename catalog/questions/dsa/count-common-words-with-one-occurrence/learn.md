## Pattern

Count how often each item appears in each collection, then combine the counts with a rule.

## Key insight

Exactly once in each list needs a count from each list. Membership alone cannot tell a word that appears once from a word that appears twice.

## Questions that lead there

1. What does exactly once in one list mean, before you bring in the other list?
2. A word repeats inside the second list. Does it still count?
3. How can you tell how often a word appears in a list?
4. Which words do you need to check: every word, or only those in one of the lists?
5. Why does turning a list into a set lose the information you need?
6. How much work is one pass over each list?

## Traps

- **Checking only membership in the second list.** Ask: "Does the second list also need the word exactly once?" Let them run `repeat-in-second`.
- **Using sets.** Ask what a set knows about how many times a word appears. Let them run `repeat-in-first`.

## Prerequisites

- Hash maps (dictionaries) keyed by word.
- Counting items with a map.
