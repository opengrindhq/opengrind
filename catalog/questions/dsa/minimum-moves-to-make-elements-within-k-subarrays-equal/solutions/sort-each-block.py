def min_moves(nums: list[int], x: int, k: int) -> int:
    n = len(nums)
    # cost[start]: the fewest moves that make the block starting there equal.
    cost = []
    for start in range(n - x + 1):
        block = sorted(nums[start:start + x])
        median = block[(x - 1) // 2]
        gaps = [abs(v - median) for v in block]
        cost.append(sum(gaps))

    # best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
    INF = float("inf")
    best = [0] * (n + 1)
    for used in range(1, k + 1):
        cur = [INF] * (n + 1)
        for end in range(x, n + 1):
            first = end - x                # the newest block covers first..end - 1
            before = best[first]           # the other blocks fit in front of it
            take = before + cost[first]
            skip = cur[end - 1]            # number end - 1 is in no block
            least = min(take, skip)
            cur[end] = least
        best = cur
    return best[n]
