def two_egg_drop(n: int) -> int:
    # worst[k] is the fewest drops that settle k floors with two eggs.
    worst = [0] * (n + 1)
    for k in range(1, n + 1):
        # Drop first from floor x: a break leaves x - 1 floors for the last egg, a survival leaves k - x floors.
        worst[k] = min(1 + max(x - 1, worst[k - x]) for x in range(1, k + 1))
    return worst[n]
