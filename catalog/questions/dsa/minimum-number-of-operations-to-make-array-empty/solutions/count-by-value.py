from collections import Counter


def min_operations(nums: list[int]) -> int:
    total = 0
    for count in Counter(nums).values():
        if count == 1:
            return -1
        # The ceiling of count / 3: triples, plus one more move for a leftover pair.
        total += (count + 2) // 3
    return total
