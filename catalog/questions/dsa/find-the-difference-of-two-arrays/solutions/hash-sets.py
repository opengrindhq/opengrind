def find_difference(nums1: list[int], nums2: list[int]) -> list[list[int]]:
    first, second = set(nums1), set(nums2)  # each value once
    only1: list[int] = []
    only2: list[int] = []
    for x in first:
        in_second = x in second
        if not in_second:
            only1.append(x)
    for y in second:
        in_first = y in first
        if not in_first:
            only2.append(y)
    return [only1, only2]
