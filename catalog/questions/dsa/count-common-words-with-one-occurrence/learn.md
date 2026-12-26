## Pattern

Read each list once and write down how often each word appears in it. Then answer the question from what you wrote down.

## Key insight

"Exactly once in both lists" is two separate facts, so keep the two apart, with a map for each list. A set can't hold either fact, because it only knows whether a word is there. Once the maps are full, a word counts when it has a one in both.

## Questions that lead there

1. Show `question`. Which words count here, and what is wrong with `red`?
2. How would you find out, by hand, whether one word appears exactly once in a list? What does that cost for every word of a long list?
3. What could you write down while reading a list once, so you never have to read it again?
4. Show `read-once`, then step through it. What happens when `apple` comes back? Why is nothing read twice?
5. `words2` gets a map of its own. Why not put both lists in one map and look for a two?
6. Show `check-words`, then step through it. `apple` and `fig` are both out. How are the two cases different?
7. Only the words of `words1` are checked. Can a word that is only in `words2` be missed?
8. A word appears once in `words1` and never in `words2`. What should a lookup say for it?
9. Would it be enough to ask whether `words2` has the word? Show `only-there`, then step through it. What did the set lose?
10. How much work is one pass over each list, and what does the memory hold when no word repeats?

## Traps

- **Only asking whether the second list has the word.** Ask: "Does the second list also need the word exactly once?" Let them run `repeat-in-second`.
- **Turning both lists into sets.** Ask what a set knows about how often a word appears. Let them run `repeat-in-first`.
- **Putting both lists in one map and looking for a two.** Ask: "Which other words end up with a two?" Let them run `example-1`, where red appears twice in the first list.

## Prerequisites

- Lists, and a single pass over them.
- A map from a word to a number, and what a lookup in it costs.
- What a set keeps and what it drops.
