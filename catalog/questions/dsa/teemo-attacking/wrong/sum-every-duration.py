def find_poisoned_duration(time_series: list[int], duration: int) -> int:
    # Wrong on purpose: counts every strike's full duration, so overlapping seconds are counted twice.
    return len(time_series) * duration
