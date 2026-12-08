from collections import Counter


def majority_element(nums: list[int]) -> list[int]:
    counts = Counter(nums)
    return [v for v, c in counts.items() if 3 * c > len(nums)]
