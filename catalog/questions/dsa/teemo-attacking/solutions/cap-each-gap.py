def find_poisoned_duration(time_series: list[int], duration: int) -> int:
    # No later strike resets the last one, so it always counts in full.
    total = duration
    for i in range(len(time_series) - 1):
        strike, next_strike = time_series[i], time_series[i + 1]
        gap = next_strike - strike
        # The poison ends when it runs out or when the next strike resets it, whichever comes first.
        added = min(duration, gap)
        total += added
    return total
