## Scan the array on every pick

Keep the array. On each pick, walk it. Keep one answer, and when the walk meets the m-th match, let it replace the answer with chance 1 in m. After the walk, every match has the same chance of being the answer. This is correct and needs only O(1) extra space, but each call touches all 20,000 numbers. With up to 10,000 calls that is about 2 × 10⁸ steps, which is too slow in Python. Time O(n) per pick.

## Map each value to its indices, pick from the list

Do the work once, in the constructor. Walk the array and record, for each value, the list of positions where it appears. A pick then chooses one entry from the target's list uniformly at random. Every match is exactly one entry, so every match has the same chance. Building the map takes O(n) time and O(n) space, and each pick is O(1).

Here is `nums = [4, 7, 4, 9]`. The map is `4 → [0, 2]`, `7 → [1]`, `9 → [3]`. A call to `pick(4)` chooses between 0 and 2, and each has chance one half.

The coin-flip version of the walk looks close, but it is wrong. A fair flip gives the third match a one-half chance, when it should have one in three. Later matches then win too often, and the first match is too rare.
