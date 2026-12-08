## Add up every piece

Take each start position in turn, and add the numbers one at a time. Each running total that equals k is one piece, so count it. Every piece starts at some position and ends at some later one, so this checks them all.

It is correct but slow. A list of 20,000 numbers has about 200 million pieces, and each one takes a step to check: O(n^2) time, O(1) space. On short lists it is fine. At the largest limit it is too slow.

## Count earlier running totals

Keep a running total from the start of the list. A piece from just after some earlier position to the current one sums to the current total minus that earlier total. So the piece sums to k exactly when the earlier total was the current total minus k.

Keep a count of each running total seen so far, with the empty start (total 0) counted once. At each number, add the count of the earlier totals equal to the current total minus k to the answer. Then count the current total, so that a piece is never matched with itself.

Take nums = 4, -1, 2, 3, 1 with k = 5. The running totals are 0, 4, 3, 5, 8, 9. At 5, the total minus k is 0, which came up once: the piece 4, -1, 2. At 8, the total minus k is 3: the piece 2, 3. At 9, it is 4: the piece -1, 2, 3, 1. That is three pieces.

The list is read once, and each step does a constant amount of map work: O(n) time, and the map holds up to n + 1 totals, so O(n) space.
