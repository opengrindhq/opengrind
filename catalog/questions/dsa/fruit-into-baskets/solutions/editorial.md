## Walk from every tree

Pick a starting tree. Walk right, adding each tree's kind to a set, and stop as soon as the set holds three kinds. Record how many trees the walk covered. Then do the same from the next tree, and keep the longest walk. This is correct, but the walks overlap. If the row is one kind, every walk runs to the end, so about n^2 / 2 steps happen. The time is O(n^2), and the extra space is O(1), because the set never holds more than three kinds.

## Slide a run across the row

Keep a run with a left end and a right end, and a count of each kind in the run. Move the right end forward one tree at a time and add that tree to the counts. If the run now has three kinds, move the left end forward, lowering the count of the tree it leaves. A kind whose count reaches zero is removed. Stop shrinking once the run has two kinds again. After each step, the run is a valid walk, so keep the longest length seen.

The run never moves back, so each tree enters it once and leaves it at most once. The time is O(n). The counts never hold more than three kinds, so the extra space is O(1).

Take the first example, 3 3 3 1 2 1 1 2 3 3 4. The run grows to 3 3 3 1, length 4. The next tree, 2, brings a third kind, so the three 3s leave and the run is 1 2. It grows through 1 1 2 to 1 2 1 1 2, length 5. The next tree, 3, brings a third kind. Shrink from the left: the leading 1, 2, 1 and 1 leave, and the run is 2 3. It grows to 2 3 3, length 3, and the final 4 forces the 2 out, leaving 3 3 4, length 3. The longest run was 5.
