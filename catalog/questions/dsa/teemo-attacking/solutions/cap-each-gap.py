def find_poisoned_duration(time_series: list[int], duration: int) -> int:
    # The last strike always lasts its full duration. Each earlier strike lasts until the next strike or its duration, whichever is shorter.
    total = duration
    for i in range(len(time_series) - 1):
        total += min(duration, time_series[i + 1] - time_series[i])
    return total
