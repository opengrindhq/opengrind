## Try every one-letter change

Store the words in a set. For a search word, replace each letter in turn with each of the other 25 letters. If any changed word is in the set, the answer is true.

This is correct, and it is short. Each candidate costs a copy of the word, so a search takes about 26 × L² steps for a word of length L. With at most 100 searches of length 100, that is still quick.

## Compare with each stored word of the same length

A stored word matches only if it has the same length and exactly one position differs. So go through the stored words. Skip any of a different length. For the rest, count the differing positions, and stop as soon as the count reaches two. A word with exactly one difference is a match.

Each comparison reads at most one word's worth of letters, so a search costs O(D × L) time for D stored words. No copies are made, and the extra space is only the stored words.

Walk through `["gate", "gold"]` with the search word `gote`. Both words have four letters. Against `gate`, the letters are g = g, o ≠ a (one difference), t = t, e = e. That is exactly one difference, so the answer is true. `gold` would also be checked if `gate` had failed, but the search stops there.

For `gate` as the search word, `gate` gives zero differences and `gold` gives three. Neither is exactly one, so the answer is false.
