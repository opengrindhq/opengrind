## Try every pair of lines

Along one direction, a line only needs to sit at the far edge of some block, so those edges are the only places to try. Take every pair of edge positions, and check the two lines. Each block must sit wholly inside one of the three strips, and each strip must hold at least one block. Do this for both directions.

There are up to m² pairs for m blocks, and each check reads all m blocks, so the time is O(m³) per direction, with O(m) space for the edge positions. At 100,000 blocks that is far too slow.

## Sort and count the gaps

Take one direction, say up and down. Sort the blocks by where they start. Walk through them and keep the furthest top edge seen so far.

A line fits in front of block `i` exactly when block `i` starts at or after that furthest edge. Then every earlier block is below the line, and none reaches past it. Count these places.

Two places give three strips. The first strip holds the first block, the last strip holds the last block, and the middle strip holds the blocks between the two places, which is at least one. So the answer is yes when the count reaches two. Do the same for left and right, and answer yes if either direction works.

The sort dominates, so the time is O(m log m) and the space is O(m) for the sorted copy.

Take the first example. Sorted by height, the blocks start at 0, 2 and 4. The furthest top edge starts at 1 after the first block. The second block starts at 2, which is at or after 1, so that is a place, and the furthest edge becomes 3. The third block starts at 4, which is at or after 3, so that is a second place. Two places give a yes. Left and right give no places at all.
