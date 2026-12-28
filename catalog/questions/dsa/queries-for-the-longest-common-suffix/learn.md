## Pattern

Store the words in a trie from the last letter back, and keep the best word at every node.

## Key insight

The words that share an ending are exactly the words that pass through that ending's node. So each node can hold the winner among them, and a query only has to find where its walk stops.

## Questions that lead there

1. Show `question`. Which container words share an ending with `atop`, and why does `top` win?
2. Why does `cat` get `go`, when they share nothing?
3. How would you answer one query with no cleverness at all? Show `scan`, then step through it.
4. How many pairs is that for 10,000 queries and 10,000 words?
5. `hop`, `stop` and `top` all end in `op`. How could we store that ending only once?
6. From which end should a word go in, if a query is matched from its last letter?
7. When a word passes a node that already holds another word, which one should the node keep? Show `build`, then step through it.
8. What does the root hold once every word is in, and which queries need it?
9. When does a query's walk stop, and what does it find there? Show `walk`, then step through it.
10. Why is one word at each node enough?
11. How many steps does it all take, in terms of the letters in both lists?

## Traps

- **Keeping the first word at a node.** Ask: "Two words share this ending. Which one does the task want?" Let them run `shorter-later-trap`.
- **Letting an equal word take over.** Ask what happens when a second word is just as long. Let them run `identical-words`.
- **Forgetting the root.** Ask what a query gets when even its last letter matches nothing. Let them run `no-shared-ending`.
- **Picking the shortest word too early.** Ask whether a short word can beat a longer shared ending. Let them run `longer-ending-wins`.
- **Matching from the front.** Ask which end of the word the task is about. Let them run `prefix-only-match`.

## Prerequisites

- Maps or arrays looked up by a letter.
- Following a path down a tree one step at a time.
