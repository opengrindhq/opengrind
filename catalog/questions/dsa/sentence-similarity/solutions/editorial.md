## Look up each pair in both directions

Two sentences are similar when they have the same length and, at every position, the two words are equal or form a listed pair. A pair works in either order, so each listed pair goes into a set twice, once as `x` then `y`, once as `y` then `x`.

Then walk the sentences together. At each position, if the words are equal, move on. If they differ, check whether that ordered pair is in the set. If it is not, the sentences are not similar, and the answer is no.

Similarity does not chain. A lookup checks one pair of words at a time, so a chain of two pairs never makes a word similar to the word at the end of the chain. That is the rule the set handles for free.

Walk-through with `fast car` and `quick car`, with pairs `fast rapid` and `rapid quick`. Both sentences have two words. The first position holds `fast` and `quick`, which differ. The set holds `fast rapid`, `rapid fast`, `rapid quick` and `quick rapid`, but not `fast quick`. The answer is no.

Building the set takes time proportional to the number of pairs. Checking the sentences takes time proportional to their length. The total time is `O(n + p)` for `n` words and `p` pairs, and the space is `O(p)` for the set.
