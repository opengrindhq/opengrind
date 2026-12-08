def find_minimum_time(strength: list[int], k: int) -> int:
    n = len(strength)
    INF = float("inf")
    # best[mask]: the least minutes that break exactly the locks in mask.
    best = [INF] * (1 << n)
    best[0] = 0
    for mask in range(1 << n):
        if best[mask] == INF:
            continue
        factor = 1 + bin(mask).count("1") * k
        for i in range(n):
            if not mask >> i & 1:
                minutes = -(-strength[i] // factor)  # rounded up
                best[mask | 1 << i] = min(best[mask | 1 << i], best[mask] + minutes)
    return best[(1 << n) - 1]
