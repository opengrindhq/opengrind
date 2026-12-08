def minimum_total_cost(nums1: list[int], nums2: list[int]) -> int:
    # Slip: a helper only has to differ from the common value in nums1, forgetting that it must also
    # differ from it in nums2, since the common value will land on the helper's index.
    n = len(nums1)
    matching = [i for i in range(n) if nums1[i] == nums2[i]]
    if not matching:
        return 0
    counts: dict[int, int] = {}
    for i in matching:
        counts[nums1[i]] = counts.get(nums1[i], 0) + 1
    common, most = max(counts.items(), key=lambda kv: kv[1])
    total = sum(matching)
    needed = 2 * most - len(matching)
    if needed <= 0:
        return total
    for j in range(n):
        if nums1[j] != nums2[j] and nums1[j] != common:
            total += j
            needed -= 1
            if needed == 0:
                return total
    return -1
