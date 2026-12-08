def split_array(nums: list[int], k: int) -> int:
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + x
    INF = float("inf")
    # best[i]: smallest largest-part sum for the first i numbers, using the parts counted so far.
    best = [0] + [INF] * n
    for _ in range(k):
        nxt = [INF] * (n + 1)
        for i in range(1, n + 1):
            for p in range(i):
                nxt[i] = min(nxt[i], max(best[p], prefix[i] - prefix[p]))
        best = nxt
    return best[n]
