def max_power(stations: list[int], r: int, k: int) -> int:
    n = len(stations)
    power = [sum(stations[max(0, i - r):i + r + 1]) for i in range(n)]

    def stations_needed(target: int) -> int:
        # Walk left to right. A short city gets its missing stations as far right as their range
        # reaches, so they also help the cities after it.
        now = power[:]
        built = [0] * n
        for i in range(n):
            short = target - now[i]
            if short > 0:
                build = min(n - 1, i + r)
                built[build] += short
                first, last = build - r, min(n - 1, build + r)
                now[first:last + 1] = [p + short for p in now[first:last + 1]]
        total = sum(built)
        return total

    best = min(power)
    while True:
        target = best + 1
        needed = stations_needed(target)
        if needed > k:
            return best  # a higher target never needs fewer stations
        best = target
