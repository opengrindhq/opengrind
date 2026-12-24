def intersect(nums1: list[int], nums2: list[int]) -> list[int]:
    pool = list(nums2)  # the copies nobody has matched yet
    result = []
    for value in nums1:
        if value in pool:
            place = pool.index(value)
            pool.pop(place)  # used: it can't match another copy
            result.append(value)
    return result
