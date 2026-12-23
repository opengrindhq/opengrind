def split_array(nums: list[int], k: int) -> int:
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + x
    INF = float("inf")
    # best[i]: smallest largest-part sum for the first i numbers, using the parts counted so far.
    best = [0] + [INF] * n
    for count in range(1, k + 1):
        fewer, best = best, [INF] * (n + 1)  # fewer: the same scores with one part fewer
        for i in range(1, n + 1):
            # Position p: the last part starts at nums[p], after the first p numbers.
            front = fewer[:i]
            last = [prefix[i] - before for before in prefix[:i]]
            score = [max(f, s) for f, s in zip(front, last)]
            best[i] = min(score)
    return best[n]
