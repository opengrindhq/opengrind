## Collect every word, then take the smallest

Walk the tree once. Each time a leaf is reached, spell its word: the letters from the leaf up to the root. Keep all the words and return the smallest. This is correct. Each word can take up to n steps to spell, and there can be many leaves, so the time is O(n·h), where h is the height of the tree. It also keeps every word in memory at once.

## Walk once and keep the best word

A walk down the tree meets the letters of a path in root-first order. The word for a leaf is those letters read backwards, from the leaf up. So keep one array of letters, indexed by depth. Overwrite the entry for each depth as the walk goes, which keeps it equal to the current path. At each leaf, spell the word from that depth back to zero, and keep it if it is smaller than the best so far.

The walk uses an explicit stack, so a deep chain does not overflow the call stack. Time is still O(n·h), because each leaf spells a word as long as its path. Space is O(h): one path and one best word.

On `[0, 1, 0, 1, null, null, 2]`, the walk goes like this:

- The root sets depth 0 to a. It pushes the left child, then the right child, so the right child is walked first.
- The right child (a) sets depth 1. Its leaf sets depth 2 to c and spells `caa`. That is the best so far.
- The left child (b) overwrites depth 1 with b. Its leaf sets depth 2 to b and spells `bba`, which is smaller, so it becomes the best.

The answer is `bba`.
