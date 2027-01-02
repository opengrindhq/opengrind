def find_minimum_time(strength: list[int], k: int) -> int:
    n = len(strength)
    INF = float("inf")
    full = 1 << n
    # best[mask]: the least minutes that break exactly the locks in mask.
    best = [INF] * full
    best[0] = 0
    for mask in range(full):
        if best[mask] == INF:
            continue
        broken = bin(mask).count("1")
        factor = 1 + broken * k
        for i in range(n):
            if not mask >> i & 1:
                nxt = mask | 1 << i
                minutes = -(-strength[i] // factor)  # rounded up
                cost = best[mask] + minutes
                held = best[nxt]
                best[nxt] = kept = min(held, cost)
    return best[full - 1]
