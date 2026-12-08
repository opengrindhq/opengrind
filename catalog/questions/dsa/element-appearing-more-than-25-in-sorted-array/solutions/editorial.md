## Look for a long enough run

The array is sorted, so all copies of a value sit next to each other. If one value has more than a quarter of the copies, its run has at least `n / 4 + 1` entries, where `n` is the length. That run contains a whole block of that many neighbours, so some block inside the array is all one value.

Here `n / 4` is rounded down. Slide a block of length `n / 4 + 1` from the start. Compare the first and last entries of the block. If they match, every entry between them matches too, so the block is one value, and that value is the answer. Otherwise move on by one.

Take `3, 5, 5, 5, 5, 9, 12, 20`. The array has 8 entries, so the block length is 8 / 4 + 1 = 3. The first block, `3, 5, 5`, does not match at its ends. The second block, `5, 5, 5`, does, so the answer is 5.

Time is O(n): at most one check per start position. Space is O(1).

The simpler alternative counts each distinct value by scanning the whole array. It gives the same answer, but it rescans the array for every value, so its work grows with the number of distinct values times the length. At 10,000 entries it still runs, but the single pass above is the one to use.
