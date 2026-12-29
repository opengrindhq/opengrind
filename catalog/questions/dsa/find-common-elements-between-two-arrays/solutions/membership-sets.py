def find_intersection_values(nums1: list[int], nums2: list[int]) -> list[int]:
    in_nums1, in_nums2 = set(nums1), set(nums2)
    answer1 = answer2 = 0
    for x in nums1:
        in_second = x in in_nums2
        if in_second:
            answer1 += 1
    for y in nums2:
        in_first = y in in_nums1
        if in_first:
            answer2 += 1
    return [answer1, answer2]
