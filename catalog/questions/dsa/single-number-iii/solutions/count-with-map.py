from collections import Counter


def single_number(nums: list[int]) -> list[int]:
    counts = Counter(nums)
    return [x for x in counts if counts[x] == 1]
