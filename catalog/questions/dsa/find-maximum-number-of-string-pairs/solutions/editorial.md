## Compare every pair of words

Look at every pair of words. A pair forms when one word is the other written backwards. Because the words are all different, each word has at most one partner, so every match found is a real pair and no word is used twice.

With 50 words there are at most 1,225 pairs to look at, so this takes O(n²) time and O(1) space. The limit keeps it small enough to be a sound answer.

## Pair each word with a waiting partner

Each word has exactly one possible partner: its reverse. So keep a set of the words still waiting for a partner. For each word, check whether its reverse is in the set. If it is, count a pair and remove the reverse, since that word is now used. If it is not, add the word to the set and wait.

A word that reads the same both ways is its own reverse. It is never in the set when it is checked, so it waits and never pairs. Every check and update takes constant time, so the pass is O(n) time and O(n) space.

Walk through `["ox", "ab", "xo", "ba", "yy"]`. The word ox finds no reverse waiting, so it waits. Then ab waits too. The word xo finds ox waiting: that is a pair, and ox leaves the set. The word ba finds ab waiting, another pair. The word yy waits and is never paired. The answer is 2.
