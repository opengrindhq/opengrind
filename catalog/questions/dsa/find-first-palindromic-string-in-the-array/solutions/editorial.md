## Reverse each word and compare

A word reads the same both ways exactly when it equals its reverse. So for each word in order, build the reversed copy and compare. Return the first word that matches, or the empty string if none does.

This is correct. It is O(total length) time, but it builds a reversed copy of every word it checks, which costs extra space.

## Compare letters from both ends

Check each word without copying it. Put one index on the first letter and one on the last. While they point at equal letters, move the first index forward and the last index backward. Stop at the first mismatch or when the indexes meet.

If the indexes meet, every pair matched, so the word is a palindrome. Single-letter words pass at once, because the indexes start equal. Each word takes at most about half its length in comparisons, so the whole list is O(total length) time and O(1) extra space.

Walk through `["stone", "ab", "tot", "ba"]`. `stone` fails at once, since `s` does not match `e`. `ab` fails, since `a` does not match `b`. `tot` passes: `t` matches `t`, then the indexes meet on `o`. So the answer is `tot`, and `ba` is never checked.
