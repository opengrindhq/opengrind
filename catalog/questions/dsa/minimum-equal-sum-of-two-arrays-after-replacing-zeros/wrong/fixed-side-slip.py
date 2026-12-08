def min_sum(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: when only one list has blanks, it never checks that the fixed sum can be reached.
    sum1, zeros1 = sum(nums1), nums1.count(0)
    sum2, zeros2 = sum(nums2), nums2.count(0)
    if zeros1 == 0 and zeros2 == 0:
        return sum1 if sum1 == sum2 else -1
    return max(sum1 + zeros1, sum2 + zeros2)
