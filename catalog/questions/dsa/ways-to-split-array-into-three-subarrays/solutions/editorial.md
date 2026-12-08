## Try every pair of cuts

Pick the two cut points: the left piece ends before the first cut, and the middle piece ends before the second. Each split costs a constant amount of work once you have running totals, so checking every pair is correct. The trouble is the count: about 5 billion pairs for 100,000 numbers. O(n²) time, O(n) space for the totals.

## Search the range of valid right cuts

Fix the left cut. Call its sum `L`. The middle piece must sum to at least `L`, and the right piece must sum to at least the middle piece.

Both rules only move one way as the middle cut moves right. The middle piece grows, so the first rule holds from some cut onward. The right piece shrinks, so the second rule holds up to some cut. The valid middle cuts form one block, and its size is the difference of its two ends.

Find both ends with a binary search over the running totals, then add the block's size. Do this for every left cut, keeping the count modulo 10^9 + 7.

On the second example, `nums = [0, 1, 1, 0, 2]`, the running totals are 0, 0, 1, 2, 2, 4. With the left piece `[0]`, the middle piece can end at index 1, 2 or 3. Its sum is 1, 2 or 2, and the right piece sums to 3, 2 or 2, so there are three good cuts. The left piece `[0, 1]` gives two more (the middle piece `[1]` or `[1, 0]`). The total is 5.

Each left cut costs O(log n) for the two searches: O(n log n) time, O(n) space.
