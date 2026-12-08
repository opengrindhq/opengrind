def min_sum(nums1: list[int], nums2: list[int]) -> int:
    sum1, zeros1 = sum(nums1), nums1.count(0)
    sum2, zeros2 = sum(nums2), nums2.count(0)
    # The least each list can reach: every blank takes the value 1.
    low1, low2 = sum1 + zeros1, sum2 + zeros2
    if zeros1 == 0 and zeros2 == 0:
        return sum1 if sum1 == sum2 else -1
    # A list with no blanks is fixed, so the target is its sum and the other list must be able to reach it.
    if zeros1 == 0:
        return sum1 if sum1 >= low2 else -1
    if zeros2 == 0:
        return sum2 if sum2 >= low1 else -1
    return max(low1, low2)
