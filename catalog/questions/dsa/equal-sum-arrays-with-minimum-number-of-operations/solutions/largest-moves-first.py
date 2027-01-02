def min_operations(nums1: list[int], nums2: list[int]) -> int:
    if sum(nums1) > sum(nums2):
        nums1, nums2 = nums2, nums1
    # nums1 now has the smaller sum and will grow; nums2 will shrink.
    gap = sum(nums2) - sum(nums1)
    # gains[g] counts the values with room g: changing one closes up to g of the gap.
    gains = [0] * 6
    for x in nums1:
        room = 6 - x
        gains[room] += 1
    for x in nums2:
        room = x - 1
        gains[room] += 1
    ops = 0
    for g in range(5, 0, -1):
        while gap > 0 and gains[g] > 0:
            gap -= g
            ops += 1
            gains[g] -= 1
    return ops if gap <= 0 else -1
