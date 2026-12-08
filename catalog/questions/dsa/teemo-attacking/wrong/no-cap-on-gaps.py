def find_poisoned_duration(time_series: list[int], duration: int) -> int:
    # Wrong on purpose: measures from the first strike to the last, ignoring that each strike's poison is cut short.
    return time_series[-1] - time_series[0] + duration
