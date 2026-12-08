def find_difference(nums1: list[int], nums2: list[int]) -> list[list[int]]:
    only1 = []
    for x in nums1:
        if x not in nums2 and x not in only1:
            only1.append(x)
    only2 = []
    for x in nums2:
        if x not in nums1 and x not in only2:
            only2.append(x)
    return [only1, only2]
