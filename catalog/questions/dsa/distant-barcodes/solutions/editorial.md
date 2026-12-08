## Sort by how often each barcode appears, then interleave

Count how many times each barcode appears. Then list the barcodes from most common to least common, repeating each one as often as it appears. Equal barcodes now sit together in one block, and the most common block comes first.

Fill the even positions (0, 2, 4, ...) with the first half of that list, and the odd positions (1, 3, 5, ...) with the second half. The first half has the ceiling of n / 2 entries, which is exactly the number of even positions.

Why does this avoid neighbours that match? The problem guarantees a valid row exists, so no barcode appears more than the ceiling of n / 2 times. The most common barcode fills the even positions from the start, and it cannot run past them into the odd ones. Any other barcode has at most as many copies, so its block is too short to reach from the even positions into the odd positions and back again. Two copies can never be next to each other.

Take the first example, barcodes = [5, 5, 7, 7, 7]. The counts are 7 three times and 5 twice. The list is 7, 7, 7, 5, 5. The three 7s fill positions 0, 2 and 4, and the two 5s fill positions 1 and 3. The row is 7, 5, 7, 5, 7.

Time is O(n log n), dominated by sorting the distinct barcodes. Space is O(n).
