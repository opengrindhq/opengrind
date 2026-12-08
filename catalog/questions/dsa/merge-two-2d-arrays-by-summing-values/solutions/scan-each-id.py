def merge_arrays(nums1: list[list[int]], nums2: list[list[int]]) -> list[list[int]]:
    result = []
    for id1, val1 in nums1:
        total = val1
        for id2, val2 in nums2:
            if id2 == id1:
                total += val2
        result.append([id1, total])
    for id2, val2 in nums2:
        if all(id1 != id2 for id1, _ in nums1):
            result.append([id2, val2])
    return sorted(result)
