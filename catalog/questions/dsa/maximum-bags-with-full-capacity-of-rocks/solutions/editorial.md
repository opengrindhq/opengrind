## Scan for the cheapest open bag each time

Every bag needs some rocks to become full, which is its gap: capacity minus rocks. Filling a bag costs exactly its gap, so the cheapest bag to finish is always the one with the smallest gap.

Keep the list of open bags. Each round, scan the whole list for the smallest gap. If the spare rocks cover it, fill that bag, spend the rocks, and remove the bag from the list. If not, stop. The count of filled bags is the answer.

This is correct, but each round scans every open bag, so the total work is O(n²). At 50,000 bags that is far too slow.

## Sort the gaps, fill from the smallest

The scan above always picks the smallest gap. So sorting the gaps once gives the same order without the repeated scans.

Sort the gaps from smallest to largest. Walk through them in that order. If the spare rocks cover the next gap, fill that bag and spend its gap. The first gap that is too big ends the walk, because every gap after it is at least as big.

Sorting costs O(n log n), and the walk is linear. Nothing else is needed.

Walk through the first example, with capacity `[4, 6, 3]`, rocks `[1, 2, 3]` and 3 spare rocks. The gaps are 3, 4 and 0. Sorted, they are 0, 3, 4. The gap 0 is covered at once, so that bag counts as full and 3 rocks are left. The gap 3 is covered, which uses all the rocks and fills a second bag. The gap 4 is too big, so the answer is 2.
