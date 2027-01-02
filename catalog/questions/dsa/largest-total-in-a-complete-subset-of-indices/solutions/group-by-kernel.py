def maximum_sum(nums: list[int]) -> int:
    n = len(nums)
    # leftover[i] is the squarefree part of i: every square factor of i is divided out.
    leftover = list(range(n + 1))
    d = 2
    while d * d <= n:
        sq = d * d
        for m in range(sq, n + 1, sq):
            while leftover[m] % sq == 0:
                leftover[m] //= sq
        d += 1
    # Two positions multiply to a square exactly when their leftovers match.
    sums = {}
    for i in range(1, n + 1):
        k = leftover[i]
        value = nums[i - 1]
        total = sums.get(k, 0) + value
        sums[k] = total
    return max(sums.values())
