## Walk the swaps of each word

Two friends are always one swap apart, so the friends of a word can be found by trying swaps. From each word that has not been reached yet, try every swap of two positions. Keep each result that is in the list, and keep going from those words until the group runs out. Each walk gives one group.

This is correct. But a word of length 300 has about 45,000 swaps, and each swap builds a new string of 300 letters, for 300 words. That is O(n L^3), far too slow.

## Compare every pair and join friends

Two words are friends when they are equal, or when they differ in exactly two places. For anagrams, two differing places always swap into each other, so no other test is needed.

Start with one group per word. For every pair of words, check whether they are friends. If they are, join their groups with a union-find structure, and the count goes down by one, but only when the two words were in different groups. The answer is the number of groups left at the end. Friendship chains are handled for free, because a join connects everything that is reachable.

Walk through example 1, `aabb`, `abab`, `bbaa`, `baba`. The pairs `aabb`–`abab`, `abab`–`bbaa` and `aabb`–`baba` each differ in two places, so each joins two groups. Starting from 4 groups, the first join leaves 3, the second leaves 2, and the third leaves 1. The answer is 1.

The check for each pair costs O(L), so the whole pass is O(n^2 L) time and O(n) space. Comparing the words as big numbers with XOR makes each check run at C speed in Python.
