def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    result = []
    for x in nums1:
        if x not in result and any(y == x for y in nums2):
            result.append(x)
    return result
