from math import gcd


def minimum_increments(nums, target):
    k = len(target)
    full = (1 << k) - 1
    # lcm_of[group]: the least common multiple of the targets in the group (a bitmask over the targets).
    lcm_of = [1] * (full + 1)
    for group in range(1, full + 1):
        rest = group & (group - 1)
        low = (group ^ rest).bit_length() - 1
        a, t = lcm_of[rest], target[low]
        lcm_of[group] = a * t // gcd(a, t)

    INF = float("inf")
    best = [INF] * (full + 1)  # best[served]: fewest moves so far to serve the targets in served
    best[0] = 0
    for value in nums:
        # cost[group]: moves to raise value to the next multiple of each group's least common multiple.
        cost = [(-value) % lcm_of[group] for group in range(full + 1)]
        upcoming = best[:]
        for served in range(full + 1):
            if best[served] == INF:
                continue
            free_bits = full ^ served
            group = free_bits
            while group:
                covered = served | group
                total = best[served] + cost[group]
                upcoming[covered] = kept = min(upcoming[covered], total)
                group = (group - 1) & free_bits
        best = upcoming
    return best[full]
