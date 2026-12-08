def max_performance(n: int, speed: list[int], efficiency: list[int], k: int) -> int:
    workers = sorted(zip(efficiency, speed), reverse=True)
    best = 0
    seen_speeds = []

    for eff, spd in workers:
        seen_speeds.append(spd)
        top_k = sorted(seen_speeds, reverse=True)[:k]
        best = max(best, sum(top_k) * eff)

    return best % 1_000_000_007
