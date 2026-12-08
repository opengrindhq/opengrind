from collections import Counter


def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: pairs first, and an odd copy left over costs its own move.
    total = 0
    for count in Counter(nums).values():
        if count == 1:
            return -1
        total += count // 2 + count % 2
    return total
