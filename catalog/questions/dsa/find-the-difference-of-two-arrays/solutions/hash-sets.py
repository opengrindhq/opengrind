def find_difference(nums1: list[int], nums2: list[int]) -> list[list[int]]:
    first, second = set(nums1), set(nums2)
    only1 = [x for x in first if x not in second]
    only2 = [x for x in second if x not in first]
    return [only1, only2]
