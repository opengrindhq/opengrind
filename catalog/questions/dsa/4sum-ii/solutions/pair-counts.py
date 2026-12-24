def four_sum_count(nums1: list[int], nums2: list[int], nums3: list[int], nums4: list[int]) -> int:
    counts = {}  # sum of one number from nums1 and one from nums2 -> how many pairs make it
    for a in nums1:
        for b in nums2:
            first = a + b
            counts[first] = counts.get(first, 0) + 1
    tuples = 0
    for c in nums3:
        for d in nums4:
            second = c + d
            need = -second  # the only first sum that brings the total to zero
            found = counts.get(need, 0)
            tuples += found
    return tuples
