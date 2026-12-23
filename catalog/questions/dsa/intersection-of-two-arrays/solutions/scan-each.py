def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    result: list[int] = []
    for x in nums1:
        if x in result:
            continue  # an earlier copy of x is already in the answer
        for y in nums2:
            if y == x:
                result.append(x)
                break
    return result
