def next_order(order):
    # The next different order of the same numbers, or None after the last one.
    i = len(order) - 2
    while i >= 0 and order[i] >= order[i + 1]:
        i -= 1
    if i < 0:
        return None
    j = len(order) - 1
    while order[j] <= order[i]:
        j -= 1
    after = order[:]
    after[i], after[j] = after[j], after[i]
    after[i + 1:] = reversed(after[i + 1:])
    return after


def min_prefix_distinct_sum(nums: list[int]) -> int:
    best = float("inf")
    upcoming = sorted(nums)
    while upcoming is not None:
        order = upcoming
        seen = set()
        counts = []
        for x in order:
            seen.add(x)
            counts.append(len(seen))
        total = sum(counts)
        best = min(best, total)
        upcoming = next_order(order)
    return best
