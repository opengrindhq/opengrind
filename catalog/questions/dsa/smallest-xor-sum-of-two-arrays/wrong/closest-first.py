def smallest_xor_sum(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: each value takes its closest unused partner, in order.
    n = len(nums1)
    used = [False] * n
    total = 0
    for i in range(n):
        best_j = best_added = -1
        for j in range(n):
            added = nums1[i] ^ nums2[j]
            if not used[j] and (best_j < 0 or added < best_added):
                best_j = j
                best_added = added
        used[best_j] = True
        total += best_added
    return total
