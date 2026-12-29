from bisect import bisect_left


def maximum_beauty(flowers: list[int], new_flowers: int, target: int, full: int, partial: int) -> int:
    flowers = sorted(flowers)
    n = len(flowers)
    if flowers[0] >= target:
        return n * full
    prefix = [0]
    for f in flowers:
        prefix.append(prefix[-1] + f)
    best = 0
    cost_complete = 0
    for c in range(n + 1):
        if c > 0:
            # The c largest gardens are the cheapest ones to finish.
            cost_complete += max(0, target - flowers[n - c])
        if cost_complete > new_flowers:
            break
        if c == n:
            score = n * full
            best = max(best, score)
            break
        budget = new_flowers - cost_complete
        rest = n - c  # the smallest gardens stay incomplete
        low, high = flowers[0], target - 1
        while low < high:
            mid = (low + high + 1) // 2
            # The gardens below mid that stay incomplete, and what lifting them all to mid costs.
            cnt = min(rest, bisect_left(flowers, mid))
            cost = mid * cnt - prefix[cnt]
            if cost <= budget:
                low = mid
            else:
                high = mid - 1
        score = c * full + low * partial
        best = max(best, score)
    return best
