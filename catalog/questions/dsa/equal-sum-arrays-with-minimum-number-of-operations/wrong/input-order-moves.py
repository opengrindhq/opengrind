def min_operations(nums1, nums2):
    # Wrong on purpose: takes the changes in the order they appear, not the biggest first.
    if sum(nums1) > sum(nums2):
        nums1, nums2 = nums2, nums1
    gap = sum(nums2) - sum(nums1)
    gains = [6 - x for x in nums1] + [x - 1 for x in nums2]
    ops = 0
    for g in gains:
        if gap <= 0:
            break
        if g > 0:
            move = min(g, gap)
            gap -= move
            ops += 1
    return ops if gap <= 0 else -1
