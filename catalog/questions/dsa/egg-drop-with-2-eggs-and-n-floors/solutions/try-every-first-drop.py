def two_egg_drop(n: int) -> int:
    # worst[k]: the fewest drops that always settle k floors with two eggs
    worst = [0] * (n + 1)
    for k in range(1, n + 1):
        # Drop first from floor x. A break leaves x - 1 floors, and the last egg climbs them one by one.
        # A survival leaves the k - x floors above, with both eggs.
        if_breaks = [x - 1 for x in range(1, k + 1)]
        if_survives = [worst[k - x] for x in range(1, k + 1)]
        worse = [max(b, s) for b, s in zip(if_breaks, if_survives)]
        best = min(worse)
        worst[k] = best + 1
    return worst[n]
