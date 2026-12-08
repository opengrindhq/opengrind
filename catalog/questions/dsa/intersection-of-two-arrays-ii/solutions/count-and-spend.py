from collections import Counter


def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    tally = Counter(nums1)
    result = []
    for value in nums2:
        if tally[value] > 0:
            tally[value] -= 1
            result.append(value)
    return result
