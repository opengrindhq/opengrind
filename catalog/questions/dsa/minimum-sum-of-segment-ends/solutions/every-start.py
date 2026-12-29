def min_segment_end_sum(nums: list[int], targets: list[int]) -> int:
    INF = float("inf")
    n = len(nums)
    # before[i]: least total for the first i numbers, cut into the pieces handled so far
    before = [0] + [INF] * n
    for t in targets:
        after = [INF] * (n + 1)
        ands = []  # ands[start]: the AND of nums[start..end]
        for end, x in enumerate(nums):
            ands = [value & x for value in ands] + [x]
            fits = [start for start in range(end + 1) if ands[start] == t]
            cheapest = min([before[start] for start in fits], default=INF)
            # this piece ends at nums[end], so it is worth x
            total = cheapest + x
            after[end + 1] = total
        before = after
    return before[n] if before[n] < INF else -1
