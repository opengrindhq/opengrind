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
        # kept[head:] holds the cuts that can still win, earliest first. Seen as a line over the rate, cut a starts
        # at before[a] and climbs by the cost after it, so a later cut climbs more slowly.
        kept = []
        head = 0
        for b in range(pieces, n + 1):
            a = b - 1
            if before[a] < INF:
                while len(kept) - head >= 2:
                    first, middle = kept[-2], kept[-1]
                    extra_middle, saved_middle = before[middle] - before[first], total[middle] - total[first]
                    extra_new, saved_new = before[a] - before[middle], total[a] - total[middle]
                    # Middle beats first from rate extra_middle / saved_middle, and a beats middle from
                    # extra_new / saved_new. Multiplied out, so nothing is rounded.
                    if extra_new * saved_middle > extra_middle * saved_new:
                        break
                    kept.pop()
                kept.append(a)
            # The rate only rises with b, so a cut that falls behind never leads again.
            rate = prefix[b] + k * pieces
            while len(kept) - head >= 2:
                first, second = kept[head], kept[head + 1]
                first_total = before[first] + rate * (total[b] - total[first])
                second_total = before[second] + rate * (total[b] - total[second])
                if second_total > first_total:
                    break
                head += 1
            cut = kept[head]
            covered = total[b] - total[cut]
            price = before[cut] + rate * covered
            best[b] = price
        answer = min(answer, best[n])
    return answer
