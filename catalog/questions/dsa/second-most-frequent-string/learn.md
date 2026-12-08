## Pattern

Count first, then rank the counts to pick out one place.

## Key insight

Once every word has a count, the question is only about order. Counting each distinct word takes one pass over the list. The second entry of the ranking, taken from the highest count down, is the answer. Because every count is different, that place is never a tie.

## Questions that lead there

1. If you knew how often each word appears, how would you find the most frequent one?
2. What do you need to store for each word, and how many entries will that take?
3. After counting, how would you put the words in order?
4. Which place in that order is the answer?
5. What should happen when there is only one unique word?

## Traps

- **Reading the second word as it appears.** Ask whether the first appearance tells you how often a word occurs. Let them run `first-seen-trap`.
- **Taking the least frequent word.** Ask which end of the sorted list holds the most frequent word. Let them run `two-words`.
- **Forgetting the single-word case.** Ask what the answer is when there is no second place. Let them run `lone-word`.
- **Repeating one word.** Ask whether a word that appears many times still leaves no second word. Let them run `repeats-one-word`.

## Prerequisites

- Counting items with a hash map or dictionary.
- Sorting a list by a key.
