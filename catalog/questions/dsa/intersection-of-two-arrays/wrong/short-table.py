def intersection(nums1: list[int], nums2: list[int]) -> list[int]:
    # Wrong on purpose: the presence table has 1000 slots, so the value 1000 has no slot and is skipped.
    present = [False] * 1000
    for x in nums1:
        if x < 1000:
            present[x] = True
    result = []
    for y in nums2:
        if y < 1000 and present[y]:
            present[y] = False
            result.append(y)
    return result
