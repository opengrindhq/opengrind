## Clean, then compare with the reverse

Build a copy of the string that keeps only letters and digits, all in lower case. Then check whether the copy equals its own reverse. This is easy to write and easy to check by eye.

It takes O(n) time, but it also builds a second string of up to n characters, so the space is O(n).

## Compare from both ends

Skip the copy. Put one index on the first character and one on the last. If either one is not a letter or digit, move that index one step inward and try again. When both are counted characters, compare them ignoring case. If they differ, the answer is `false`. If they match, move both indices inward and go on until they meet.

The walk for `No lemon, no melon`: the first counted characters are `N` and `n`, which match. Moving inward, the `o` and `o` match, then `l` and `l`, then `e` and `e`, and so on. The comma and the spaces are stepped over on whichever side they fall. Every pair matches, the indices meet, and the answer is `true`.

This takes O(n) time, because each index moves inward only once. It takes O(1) extra space, because nothing is copied.
