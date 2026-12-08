## Add both sides for every cut

Try each cut from the first position to the second-to-last. For each one, add up the numbers on the left and add up the numbers on the right. Count the cut if the left sum is at least the right sum.

This is correct, and it is simple to write. But each cut re-adds most of the list, so the work is about n² additions. At 100,000 numbers that is far too slow.

## Running total of the left side

The total of the whole list is the same for every cut. Add it up once. Then walk left to right, keeping a running sum of the left side. For a cut after position `i`, the right side is the total minus the left sum. The cut is good when `left >= total - left`, which is the same as `2 * left >= total`.

Take the third example, `nums = [2, -4, 6, -1, 3]`. The total is 6. After the first number the left sum is 2, and twice that is 4, which is less than 6, so the cut is not good. After the second number the left sum is -2. After the third it is 4, and twice that is 8, which is at least 6, so the cut is good. After the fourth it is 3, and twice that is 6, which is equal to the total, so that cut is good too. The loop stops before the last number, which gives a count of 2.

Each number is added once to the running sum, and the total is found once. That is O(n) time and O(1) space. The running sum can reach about 10 billion, so the solutions use a 64-bit type for it.
