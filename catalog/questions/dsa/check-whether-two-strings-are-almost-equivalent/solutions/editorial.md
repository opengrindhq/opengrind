## Tally each word, then compare the tallies

Keep one counter for each of the 26 letters, all starting at zero. Walk the first word and add one to the counter of each letter. Walk the second word and take one away from the counter of each letter. When both walks are done, each counter holds the difference in that letter's count between the two words, with a sign.

The words are close exactly when every counter is between minus three and plus three. Check all 26 counters. Any counter beyond that range means the answer is false.

Walk through example 1, word1 = xxyz and word2 = zzzz. After the first word, x is at 2, y is at 1, and z is at 1. After the second word, z drops by 4 and ends at minus 3. The counters for x, y and z are 2, 1 and minus 3. All of them lie within three of zero, so the answer is true.

The work is one step per letter of each word, so O(n) time for words of length n. The 26 counters take constant space, so the space is O(1).

Two mistakes come up often. The first is a strict comparison, which rejects a gap of exactly three. The second is to look only at letters from the first word, which misses a letter that appears only in the second word.
