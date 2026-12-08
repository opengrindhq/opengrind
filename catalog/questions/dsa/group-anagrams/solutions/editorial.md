## Compare with the groups

Keep a list of groups. For each word, check it against the first word of each group, and join the first group that matches. If none matches, start a new group. The answer is right, but each word may be checked against many groups, and each check sorts two strings. With 10,000 words this is far too slow.

## Group by the sorted letters

Two words are anagrams exactly when their letters, sorted, come out the same. So sort each word's letters and use the result as a key. Collect the words in a map from key to list, and each list is a group. Sorting one word costs O(L log L) for a word of length L, so the total is O(n * L log L). With words of at most 100 letters, this is fast enough; it is simply more work than the next approach.

## Group by the letter counts

Sorting is not needed. Count how many times each letter appears in the word, giving 26 counts, and use those counts as the key. Two words have the same counts exactly when they are anagrams. Counting takes one pass over the word, so the total is O(n * L), where L is at most 100.

Take `["stone", "tones", "onset", "rope", "pore", "cat"]`. The counts for stone, tones and onset all match, so they share a key, and so do rope and pore. Cat has its own key. The output is the three groups, in any order.
