## Find the best remaining score for each place

Start with every athlete unplaced. For first place, scan all of them and take the highest score. Give that athlete Gold Medal and remove them from the unplaced group. Repeat for second and third place with Silver Medal and Bronze Medal. Every later place gets its number as text.

Each place needs one full scan of the unplaced athletes, so the total work is about n squared divided by two. The time is O(n^2), and the extra space is O(n).

## Order the athletes by score, then label in that order

Pair each score with its index, and order the pairs from highest score to lowest. The first pair is the first place, the second pair is the second place, and so on. The place of the pair at position `p` in that order is `p + 1`.

For each place, write its label into the answer at the index stored with the pair. Places 1 to 3 get the medal names. Every other place gets its number as text.

On the first example, `[7, 3, 9]`, the order is 9 (index 2), 7 (index 0), 3 (index 1). So index 2 gets Gold Medal, index 0 gets Silver Medal and index 1 gets Bronze Medal. The answer is `["Silver Medal", "Bronze Medal", "Gold Medal"]`.

Ordering costs O(n log n) time, and writing the labels is one pass. The answer uses O(n) space.
