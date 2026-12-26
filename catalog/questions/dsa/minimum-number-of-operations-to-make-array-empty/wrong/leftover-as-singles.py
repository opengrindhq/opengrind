from collections import Counter


def min_operations(nums: list[int]) -> int:
    counts = Counter(nums)
    total = 0
    for count in counts.values():
        if count == 1:
            return -1
        # Wrong on purpose: triples first, then one move for each copy left over.
        moves = count // 3 + count % 3
        total += moves
    return total
