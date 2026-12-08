def min_operations(nums1: list[int], nums2: list[int]) -> int:
    if sum(nums1) > sum(nums2):
        nums1, nums2 = nums2, nums1
    # nums1 now has the smaller sum and will grow; nums2 will shrink.
    gap = sum(nums2) - sum(nums1)
    # gains[g] counts the single changes that can close g of the gap (g from 1 to 5).
    gains = [0] * 6
    for x in nums1:
        gains[6 - x] += 1
    for x in nums2:
        gains[x - 1] += 1
    ops = 0
    for g in range(5, 0, -1):
        while gap > 0 and gains[g] > 0:
            gap -= g
            gains[g] -= 1
            ops += 1
    return ops if gap <= 0 else -1
