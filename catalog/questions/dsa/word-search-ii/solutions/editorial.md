## Search the board once for each word

For each word, try every cell as the start. From a cell, step to a neighbour holding the next letter, never onto a cell already on the current path. If a walk spells the whole word, keep the word. Each walk is correct, but the same cells are walked again for every word. With up to 30,000 words on a 12 by 12 board, the time is O(W · m·n · 4·3^(L-1)) for words of length L, since every word walks the board again.

## One search with a trie of the words

Put the words in a trie: a tree where each step is one letter, and a word ends at the node it spells. Then start a depth-first search from every cell, moving along the board and along the trie together. A cell is marked while it is on the current path. When a walk reaches a node where a word ends, record that word and take it out, so it is not reported twice. A branch is dropped as soon as no word is left below it, so the search never walks a path that cannot spell anything.

Words that share a beginning share the walk, and a path is followed only while some word still continues it. Time is O(S + m·n·4·3^(L-1)) in the worst case, for S the total length of the words and L the longest word, but the walk never goes past what the words allow. Space is O(S) for the trie, plus O(L) for the recursion.

On the first example, `board = [["c","a","t"],["x","o","g"],["d","e","r"]]` with words `goat`, `cat`, `red`, `gore` and `oat`, the search from the top left finds `cat` through the top row. From the middle right it finds `goat`, which runs left to `o`, up to `a`, then right to `t`. From the bottom right it finds `red`. `gore` never reaches the trie's end, because the `o` and the `r` do not touch.
