from collections import Counter


def min_operations(nums: list[int]) -> int:
    counts = Counter(nums)
    total = 0
    for count in counts.values():
        if count == 1:
            return -1
        # A third of the copies, rounded up: triples, and pairs for what is left over.
        moves = (count + 2) // 3
        total += moves
    return total
