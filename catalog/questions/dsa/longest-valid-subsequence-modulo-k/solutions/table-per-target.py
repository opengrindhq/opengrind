def maximum_length(nums: list[int], k: int) -> int:
    best = 0
    for target in range(k):
        # ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
        ends = [0] * k
        for v in nums:
            m = v % k
            # A value with remainder (target - m) before it completes the pair; with no such run, it starts a new one.
            length = ends[(target - m) % k] + 1
            if length > ends[m]:
                ends[m] = length
        best = max(best, max(ends))
    return best
