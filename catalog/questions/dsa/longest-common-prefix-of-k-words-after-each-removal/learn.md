## Pattern

A trie with a count on every node, and the best answer below each node worked out once.

## Key insight

Taking a word out changes the counts on its own path and nowhere else. So check the path with one word less, and reuse the answers already worked out for the branches beside it.

## Questions that lead there

1. Show `question`. Take out `cat`. Which prefixes do at least two of the other words share?
2. How would you answer every removal with no cleverness at all? Show `recount`, then step through it.
3. Compare two steps. Which counts changed, and which did we count again for nothing?
4. Words that begin alike repeat the same letters. How could we store those letters once? Show `build`, then step through it.
5. What does the number on a node tell you?
6. Now take `car` out of the tree. Which numbers change? Which can't?
7. Where could the longest shared prefix be after that: only on the path of `car`, or somewhere else too?
8. The branches beside the path keep their counts. What could we work out once, for each node, so we never search them again? Show `deepest`, then step through it.
9. Why go from the last node made back to the root?
10. Put the two parts together. Show `removals`, then step through it. For each word, is the answer on the path or beside it?

## Traps

- **Comparing a path count with k before taking the word off.** Ask how many words are left that share the first letter. Let them run `pair-breaks`.
- **Looking only at the path.** Ask where the answer comes from when the third word is taken out. Let them run `example-1`.
- **Forgetting the branches below the word's last letter.** A longer word can go on from there. Let them run `longer-remains`.
- **Returning -1 when too few words are left.** Ask what length to give when nothing is shared. Let them run `example-3`.

## Prerequisites

- Counting with a hash map.
- Trees: a root, children and depth.
- Filling in a tree from the bottom up.
