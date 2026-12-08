OFFSET = 10_001  # maps values from -10^4 to 10^4 onto positions 1 to 20001
SIZE = 20_001


def count_smaller(nums: list[int]) -> list[int]:
    tree = [0] * (SIZE + 1)  # Fenwick tree: how many values have been seen at each position
    counts = [0] * len(nums)
    for i in range(len(nums) - 1, -1, -1):
        pos = nums[i] + OFFSET
        total = 0
        j = pos - 1
        while j > 0:
            total += tree[j]
            j -= j & -j
        counts[i] = total
        j = pos
        while j <= SIZE:
            tree[j] += 1
            j += j & -j
    return counts
