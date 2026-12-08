def min_swaps_to_maximize_last(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: the last pair is never swapped.
    n = len(nums1)
    top1, top2 = nums1[-1], nums2[-1]
    cost = 0
    for i in range(n - 1):
        keep = nums1[i] <= top1 and nums2[i] <= top2
        swap = nums2[i] <= top1 and nums1[i] <= top2
        if keep:
            continue
        if swap:
            cost += 1
            continue
        return -1
    return cost
