from collections import Counter


def min_operations(nums: list[int]) -> int:
    counts = Counter(nums)
    total = 0
    for count in counts.values():
        if count == 1:
            return -1
        # Wrong on purpose: pairs first, then a move of its own for an odd copy left over.
        moves = count // 2 + count % 2
        total += moves
    return total
