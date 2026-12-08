def smallest_xor_sum(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: each value takes its closest unused partner, in order.
    left = list(nums2)
    total = 0
    for a in nums1:
        j = min(range(len(left)), key=lambda t: a ^ left[t])
        total += a ^ left.pop(j)
    return total
