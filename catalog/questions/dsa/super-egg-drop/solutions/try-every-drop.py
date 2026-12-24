def super_egg_drop(k: int, n: int) -> int:
    INF = float("inf")
    # worst[e][f]: fewest drops that always settle f floors with e eggs
    worst = [[INF] * (n + 1) for _ in range(k + 1)]
    for e in range(k + 1):
        worst[e][0] = 0
    for e in range(1, k + 1):
        for f in range(1, n + 1):
            # Drop from floor x: x - 1 floors are left if the egg breaks, f - x if it survives.
            if_breaks = [worst[e - 1][x - 1] for x in range(1, f + 1)]
            if_survives = [worst[e][f - x] for x in range(1, f + 1)]
            worse = [max(b, s) for b, s in zip(if_breaks, if_survives)]
            best = min(worse)
            worst[e][f] = best + 1
    return worst[k][n]
