def minimum_total_cost(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    matching = [i for i in range(n) if nums1[i] == nums2[i]]
    if not matching:
        return 0
    # The matching positions must each receive a value that nums2 does not hold there. Swapping two
    # matching positions fixes both, but if one value fills more than half of them, the rest need helpers.
    counts: dict[int, int] = {}
    for i in matching:
        counts[nums1[i]] = counts.get(nums1[i], 0) + 1
    common, most = max(counts.items(), key=lambda kv: kv[1])
    total = sum(matching)
    needed = 2 * most - len(matching)
    if needed <= 0:
        return total
    # A helper must hold neither the common value in nums1 nor in nums2, so it can take the common value.
    for j in range(n):
        if nums1[j] != nums2[j] and nums1[j] != common and nums2[j] != common:
            total += j
            needed -= 1
            if needed == 0:
                return total
    return -1
