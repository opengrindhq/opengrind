def minimum_cost(nums: list[int], cost: list[int], k: int) -> int:
    INF = float("inf")
    n = len(nums)
    # prefix[b]: the sum of the first b numbers. total[b]: the sum of the first b costs.
    prefix = [0] * (n + 1)
    total = [0] * (n + 1)
    for j in range(n):
        prefix[j + 1] = prefix[j] + nums[j]
        total[j + 1] = total[j] + cost[j]
    # best[b]: the cheapest way to cut the first b numbers into exactly `pieces` pieces, INF when there is none.
    best = [0] + [INF] * n
    answer = INF
    for pieces in range(1, n + 1):
        before, best = best, [INF] * (n + 1)
        for b in range(pieces, n + 1):
            # The last piece runs from cut a (after the first a numbers) to b, and all its costs share one rate.
            rate = prefix[b] + k * pieces
            covered = [total[b] - total[a] for a in range(b)]
            offers = [before[a] + rate * covered[a] for a in range(b)]
            price = min(offers)
            best[b] = price
        answer = min(answer, best[n])
    return answer
