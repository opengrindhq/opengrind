def find_poisoned_duration(time_series: list[int], duration: int) -> int:
    poisoned = set()
    for start in time_series:
        for second in range(start, start + duration):
            poisoned.add(second)
    return len(poisoned)
