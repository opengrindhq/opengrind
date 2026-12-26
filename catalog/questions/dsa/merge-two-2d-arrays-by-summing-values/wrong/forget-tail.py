def merge_arrays(nums1: list[list[int]], nums2: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: stops as soon as one list runs out and drops the leftover pairs of the other.
    result = []
    i = j = 0
    while i < len(nums1) and j < len(nums2):
        id1, val1 = nums1[i]
        id2, val2 = nums2[j]
        if id1 == id2:
            result.append([id1, val1 + val2])
            i += 1
            j += 1
        elif id1 < id2:
            result.append([id1, val1])
            i += 1
        else:
            result.append([id2, val2])
            j += 1
    return result
