from math import gcd


def minimum_increments(nums, target):
    k = len(target)
    full = (1 << k) - 1
    # lcm[group]: the least common multiple of the targets in the group (a bitmask over the targets).
    lcm = [1] * (full + 1)
    for group in range(1, full + 1):
        rest = group & (group - 1)
        low = (group ^ rest).bit_length() - 1
        a, t = lcm[rest], target[low]
        lcm[group] = a * t // gcd(a, t)

    INF = 1 << 62
    best = [INF] * (full + 1)  # best[served]: fewest steps so far to serve exactly the targets in served
    best[0] = 0
    for value in nums:
        # Raising value to the next multiple of each group's least common multiple.
        cost = [(-value) % lcm[group] for group in range(full + 1)]
        upcoming = best[:]
        for served in range(full + 1):
            if best[served] == INF:
                continue
            free = full ^ served
            group = free
            while group:
                total = best[served] + cost[group]
                if total < upcoming[served | group]:
                    upcoming[served | group] = total
                group = (group - 1) & free
        best = upcoming
    return best[full]
