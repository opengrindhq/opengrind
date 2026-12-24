def max_performance(n: int, speed: list[int], efficiency: list[int], k: int) -> int:
    workers = sorted(zip(efficiency, speed), reverse=True)
    best = 0
    seen_speeds = []

    for eff, spd in workers:
        seen_speeds.append(spd)
        # Sort every speed seen so far again, only to find the k largest.
        ranked = sorted(seen_speeds, reverse=True)
        speed_sum = sum(ranked[:k])
        performance = speed_sum * eff
        best = max(best, performance)

    return best % 1_000_000_007
