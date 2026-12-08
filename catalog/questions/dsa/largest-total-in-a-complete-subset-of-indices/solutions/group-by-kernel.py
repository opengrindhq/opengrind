def maximum_sum(nums: list[int]) -> int:
    n = len(nums)
    # kernel[i] is the squarefree part of i: every square factor of i is stripped away.
    kernel = list(range(n + 1))
    d = 2
    while d * d <= n:
        sq = d * d
        for m in range(sq, n + 1, sq):
            while kernel[m] % sq == 0:
                kernel[m] //= sq
        d += 1
    # Positions with the same squarefree part multiply to a square, and nothing else does.
    sums = {}
    for i in range(1, n + 1):
        k = kernel[i]
        sums[k] = sums.get(k, 0) + nums[i - 1]
    return max(sums.values())
