## Rescan the words for each word

Split the string into words. For each word, loop over all the words and count the ones that equal it. Report a word only the first time it appears, so it is not listed twice.

This is correct. It is slow for long strings, because each word costs a pass over every word in the string. Time is O(w^2) for `w` words, and space is O(w) for the answer.

## Count with a map

Split the string on spaces. Runs of spaces leave empty pieces, so skip those. For each word, look up its count in a map, add one, and store it back. At the end, return each word with its count.

Each word is handled once, and each lookup takes constant time on average. Time is O(n) for a string of `n` characters, and space is O(d) for the `d` distinct words.

## Walk through example 1

Take `"  to be or not   to be  "`. The words, in order, are `to`, `be`, `or`, `not`, `to`, `be`.

With the map, `to` goes from nothing to 1, then to 2 on its second sighting. `be` ends at 2 the same way. `or` and `not` stay at 1. The answer is `to 2`, `be 2`, `or 1`, `not 1`, in any order.

The spaces at both ends and the runs of spaces add no words, so they never reach the map.
