def maximum_length(nums: list[int], k: int) -> int:
    best = 0
    for target in range(k):
        # ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
        ends = [0] * k
        for v in nums:
            m = v % k
            partner = (target - m) % k  # the remainder the value before v must leave
            before = ends[partner]  # 0 when no such value has come yet, so v starts alone
            length = before + 1
            kept = ends[m]
            if length > kept:
                ends[m] = length
        best = max(best, max(ends))
    return best
