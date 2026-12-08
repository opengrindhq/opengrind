from collections import Counter


def max_operations(nums: list[int], k: int) -> int:
    counts = Counter(nums)
    operations = 0
    for x, count_x in counts.items():
        partner = k - x
        if x == partner:
            operations += count_x // 2
        elif x < partner and partner in counts:
            # Count each pair of groups once, from the smaller side.
            operations += min(count_x, counts[partner])
    return operations
