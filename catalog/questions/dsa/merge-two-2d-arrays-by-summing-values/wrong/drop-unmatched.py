def merge_arrays(nums1: list[list[int]], nums2: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: keeps only the ids that appear in both lists.
    second = dict(nums2)
    return [[id_, val + second[id_]] for id_, val in nums1 if id_ in second]
