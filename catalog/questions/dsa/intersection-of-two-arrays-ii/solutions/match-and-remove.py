def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    pool = list(nums2)
    result = []
    for value in nums1:
        if value in pool:
            pool.remove(value)
            result.append(value)
    return result
