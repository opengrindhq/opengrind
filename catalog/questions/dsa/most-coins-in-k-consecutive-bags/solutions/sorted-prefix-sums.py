from bisect import bisect_right


def maximum_coins(coins, k):
    stretches = sorted(coins)
    starts = [a for a, _, _ in stretches]
    ends = [b for _, b, _ in stretches]
    counts = [c for _, _, c in stretches]
    full = [0]
    for a, b, c in stretches:
        full.append(full[-1] + c * (b - a + 1))

    def coins_up_to(x):
        j = bisect_right(starts, x) - 1
        if j < 0:
            return 0
        return full[j] + counts[j] * (min(x, ends[j]) - starts[j] + 1)

    candidates = {1}
    for a, b, _ in stretches:
        candidates.add(a)
        candidates.add(max(1, b + 1 - k))
    return max(coins_up_to(s + k - 1) - coins_up_to(s - 1) for s in candidates)
