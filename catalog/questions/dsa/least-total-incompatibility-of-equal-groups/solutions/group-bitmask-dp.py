from itertools import combinations


def minimum_incompatibility(nums, k):
    n = len(nums)
    m = n // k
    INF = float("inf")
    full = (1 << n) - 1
    # Every group of m positions, as a bitmask, with its values. One with no repeated value gets its incompatibility.
    groups = {sum(1 << i for i in combo): [nums[i] for i in combo] for combo in combinations(range(n), m)}
    cost = {group: max(values) - min(values) for group, values in groups.items() if len(set(values)) == m}
    best = [INF] * (full + 1)
    best[0] = 0

    def extend(used):
        # Close one more group on top of the positions already used.
        free = [i for i in range(n) if not used >> i & 1]
        # The lowest unused position must go into some group, so only groups that hold it are tried.
        low, others = free[0], free[1:]
        for combo in combinations(others, m - 1):
            group = (1 << low) | sum(1 << i for i in combo)
            if group in cost:
                total = best[used] + cost[group]
                if total < best[used | group]:
                    best[used | group] = total

    # A group only adds positions, so every way into a set comes from a smaller number.
    # Each set is checked as the loop gets to it: one that no split has reached by then is skipped.
    for used in (mask for mask in range(full) if best[mask] < INF):
        extend(used)
    return best[full] if best[full] < INF else -1
