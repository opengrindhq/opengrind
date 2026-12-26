## Pattern

Store the dictionary in a trie with the matching words on every node, then walk the query down it once.

## Key insight

A word passes through a node exactly when it starts with that node's prefix. So the node where the query's walk stops already stores the answer. The check for a correct spelling is separate: a query that is a word would match itself.

## Questions that lead there

1. Show `question`. Why are `cat`, `cats` and `cattle` returned for `catx`, and not `dog`?
2. What should come back when the query is itself a dictionary word? And when no word starts with its first letter?
3. How would you find the longest matching prefix with no cleverness at all? Show `scan`, then step through it.
4. Why can the scan stop at the first prefix that finds a word?
5. What does each shorter prefix make you do again? How many checks is that for 100,000 words and 20 letters?
6. The prefixes `c`, `ca` and `cat` differ by one letter each time. How could words that start the same share that part? Show `build`, then step through it.
7. What does the number on a node tell you once every word is in?
8. Where do you go when you read the next letter of the query? Show `walk`, then step through it.
9. The walk stops. Why is nothing missing from the words stored at that node?
10. What would the scan return for a correctly spelled query, without the first check? Show `no-check`, then step through it.
11. How much work is one more query, if the trie is already built?

## Traps

- **Suggesting words that share only the first letter.** Ask how far each suggestion really matches the query. Let them run `internel-typo`.
- **Suggesting words for a correct spelling.** Ask what the answer should be when nothing needs fixing. Let them run `exact-in-middle`.
- **Treating capital and small letters as the same.** Ask whether the statement says anything about case. Let them run `case-matters`.
- **Returning every word when nothing matches.** Ask what the walk has reached if the first letter has no node. Let them run `no-shared-start`.
- **Returning nothing when the query ends before a word does.** Ask which words are stored where the walk ends when every letter had a node. Let them run `query-is-prefix`.

## Prerequisites

- Strings and comparing them letter by letter.
- Maps looked up by a letter.
- Following a path down a tree one step at a time.
