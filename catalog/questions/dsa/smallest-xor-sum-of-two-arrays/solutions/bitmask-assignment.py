def smallest_xor_sum(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    INF = float("inf")
    full = 1 << n
    # best[mask]: the least XOR sum of pairing the first few nums1 values with exactly the nums2 values in mask.
    best = [INF] * full
    best[0] = 0
    for mask in range(full):
        if best[mask] == INF:
            continue
        i = bin(mask).count("1")  # the next nums1 value to pair
        if i == n:
            continue
        for j in range(n):
            if not (mask >> j) & 1:
                nxt = mask | (1 << j)
                added = nums1[i] ^ nums2[j]
                cost = best[mask] + added
                held = best[nxt]
                best[nxt] = kept = min(held, cost)
    return best[full - 1]
