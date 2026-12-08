from collections import Counter


def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: a leftover pair is counted as two moves instead of one.
    total = 0
    for count in Counter(nums).values():
        if count == 1:
            return -1
        total += count // 3 + count % 3
    return total
