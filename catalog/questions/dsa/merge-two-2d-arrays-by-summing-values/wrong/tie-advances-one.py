def merge_arrays(nums1: list[list[int]], nums2: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: on a shared id it adds the values but moves only the first index.
    result = []
    i = j = 0
    while i < len(nums1) and j < len(nums2):
        id1, val1 = nums1[i]
        id2, val2 = nums2[j]
        if id1 == id2:
            result.append([id1, val1 + val2])
            i += 1
        elif id1 < id2:
            result.append([id1, val1])
            i += 1
        else:
            result.append([id2, val2])
            j += 1
    result.extend([id_, val] for id_, val in nums1[i:])
    result.extend([id_, val] for id_, val in nums2[j:])
    return result
