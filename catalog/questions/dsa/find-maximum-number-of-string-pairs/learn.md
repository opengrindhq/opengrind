## Pattern

Match each item with a partner that is waiting, found by a lookup as you go.

## Key insight

Every word has exactly one possible partner, its reverse. A set of words still waiting finds that partner in one step. A word that reads the same both ways never matches itself, because it is not waiting when it is checked.

## Questions that lead there

1. What is the only word that can pair with a given word?
2. How could you tell, quickly, whether that partner has already appeared?
3. When a pair forms, what must happen to the two words afterwards?
4. Can a word that reads the same both ways ever form a pair here?
5. Why does a count of matches overstate the answer?

## Traps

- **Counting both words of a pair.** Ask how many pairs a matching couple makes. Let them run `pair-simple`.
- **Halving the non-palindromes.** Ask whether every word has a partner in the list. Let them run `no-partners`.

## Prerequisites

- Sets, with constant-time lookup and removal.
- Reversing a short string.
