from collections import Counter


def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    tally = Counter()  # value -> copies left; a value never seen counts as 0
    for value in nums1:
        tally[value] += 1
    result = []
    for value in nums2:
        left = tally[value]
        if left > 0:
            tally[value] = left - 1  # this copy is matched
            result.append(value)
    return result
