def find_intersection_values(nums1: list[int], nums2: list[int]) -> list[int]:
    in_nums1 = set(nums1)
    in_nums2 = set(nums2)
    answer1 = sum(1 for value in nums1 if value in in_nums2)
    answer2 = sum(1 for value in nums2 if value in in_nums1)
    return [answer1, answer2]
