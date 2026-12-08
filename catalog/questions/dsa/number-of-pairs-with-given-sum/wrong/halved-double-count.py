from collections import Counter


def count_pairs_with_sum(nums: list[int], target: int) -> int:
    counts = Counter(nums)
    total = 0
    for x, c in counts.items():
        total += c * counts.get(target - x, 0)
    return total // 2
