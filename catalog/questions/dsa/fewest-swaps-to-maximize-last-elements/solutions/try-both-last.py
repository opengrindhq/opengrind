def min_swaps_to_maximize_last(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    best = -1
    for swap_last in (False, True):
        # The final last values are fixed by this choice, and the swap at the last index costs one.
        if swap_last:
            top1, top2, cost = nums2[-1], nums1[-1], 1
        else:
            top1, top2, cost = nums1[-1], nums2[-1], 0
        feasible = True
        for i in range(n - 1):
            keep = nums1[i] <= top1 and nums2[i] <= top2
            swap = nums2[i] <= top1 and nums1[i] <= top2
            if keep:
                continue
            if swap:
                cost += 1
            else:
                feasible = False
                break
        if feasible and (best < 0 or cost < best):
            best = cost
    return best
