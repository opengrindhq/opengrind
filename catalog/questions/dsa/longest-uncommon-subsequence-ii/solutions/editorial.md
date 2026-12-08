## Census of subsequences

Take every distinct subsequence of every entry, and count how many entries contain each one. A subsequence counted exactly once is uncommon, by definition. The answer is the longest of those.

This is correct without any argument about which strings can win. The cost is the number of subsequences: an entry of length 10 has 2^10 subsequence positions, so the work is O(n * 2^L * L) with `L` the longest entry. It is fast at these limits, but it grows fast with length. Space is O(n * 2^L).

## Pairwise check

Only whole entries need testing. Suppose the answer is some uncommon subsequence `t` of entry `s`. Then `s` itself is uncommon too: if `s` were inside another entry, `t` would be inside that entry as well. And `s` is at least as long as `t`. So the answer is always the length of a whole entry.

For each entry, check whether it is a subsequence of any other entry, skipping its own position. Scan the other entry once with a pointer into the entry being tested. An identical copy elsewhere passes this test, so it rules the entry out. Keep the longest entry that survives. The work is O(n^2 * L) time and O(1) extra space.

On the first example, `["dog", "cat", "bird"]`: "dog" and "cat" are not subsequences of "bird" or of each other, but both are short. "bird" is not a subsequence of "dog" or "cat", since it is longer than both. Its length, 4, is the answer.
