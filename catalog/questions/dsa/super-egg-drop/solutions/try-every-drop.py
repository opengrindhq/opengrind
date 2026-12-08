def super_egg_drop(k: int, n: int) -> int:
    INF = 10 ** 9
    # worst[e][f]: fewest drops that always settle f floors with e eggs
    worst = [[INF] * (n + 1) for _ in range(k + 1)]
    for e in range(k + 1):
        worst[e][0] = 0
    for e in range(1, k + 1):
        for f in range(1, n + 1):
            worst[e][f] = min(
                1 + max(worst[e - 1][x - 1], worst[e][f - x])
                for x in range(1, f + 1)
            )
    return worst[k][n]
