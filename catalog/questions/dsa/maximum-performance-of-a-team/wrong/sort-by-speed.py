def max_performance(n: int, speed: list[int], efficiency: list[int], k: int) -> int:
    workers = sorted(zip(speed, efficiency), reverse=True)
    chosen = workers[:k]
    total_speed = sum(s for s, e in chosen)
    min_eff = min(e for s, e in chosen)
    return (total_speed * min_eff) % 1_000_000_007
