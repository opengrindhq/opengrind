## Find each random target by walking the list

Make the copies in list order, then for each node walk the original list from the head until you reach its random target. The copy at that position is the copy to link to. This is O(n²) time and O(n) space.

The limit here is 1000 nodes, so the walks add up to at most about half a million steps. That is fine at this size, and it is the simplest correct version, so it is a good first answer.

## Copies in a lookup table

Walk the list once and make a copy of every node, storing each copy under its original node. Then walk the list again. For each original, look up its copy and set the copy's next link to the copy of the original's next node, and its random link to the copy of the original's random node. An empty link has no node to look up, so it stays empty in the copy.

Take example 1, with the values 4, 9, 2, 6 and random links 9 to 4, 2 to 6, and 6 to 9. Making copies gives 4', 9', 2', 6'. In the second pass, the copy of 9 gets its random link set to the copy of 4, the copy of 2 to the copy of 6, and the copy of 6 to the copy of 9. Every link lands on a copy.

Time is O(n) for the two passes, and space is O(n) for the table.
