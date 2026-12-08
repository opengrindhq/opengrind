from collections import Counter


def max_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: a value that is its own partner counts every copy as a pair.
    counts = Counter(nums)
    operations = 0
    for x, count_x in counts.items():
        partner = k - x
        if x == partner:
            operations += count_x
        elif x < partner and partner in counts:
            operations += min(count_x, counts[partner])
    return operations
