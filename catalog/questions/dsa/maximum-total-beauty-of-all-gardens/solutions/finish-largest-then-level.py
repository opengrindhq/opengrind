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
            best = max(best, n * full)
            break
        budget = new_flowers - cost_complete
        rest = n - c  # the smallest gardens stay incomplete

        def cost_to_level(x: int) -> int:
            # Flowers needed to lift the first `rest` gardens up to level x.
            cnt = min(rest, bisect_left(flowers, x))
            return x * cnt - prefix[cnt]

        low, high = flowers[0], target - 1
        while low < high:
            mid = (low + high + 1) // 2
            if cost_to_level(mid) <= budget:
                low = mid
            else:
                high = mid - 1
        best = max(best, c * full + low * partial)
    return best
