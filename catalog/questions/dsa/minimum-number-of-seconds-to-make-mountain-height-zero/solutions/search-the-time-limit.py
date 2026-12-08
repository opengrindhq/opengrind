from math import isqrt


def min_number_of_seconds(mountain_height: int, worker_times: list[int]) -> int:
    def most_metres(seconds: int, time: int) -> int:
        # The largest block x with time * (1 + 2 + ... + x) <= seconds. The block's cost depends on its
        # triangular total, so take the largest x whose triangular number fits in seconds // time.
        budget = seconds // time
        if budget >= mountain_height * (mountain_height + 1) // 2:
            return mountain_height
        return min(mountain_height, (isqrt(8 * budget + 1) - 1) // 2)

    def can_finish(seconds: int) -> bool:
        cleared = 0
        for time in worker_times:
            cleared += most_metres(seconds, time)
            if cleared >= mountain_height:
                return True
        return False

    low, high = 0, min(worker_times) * mountain_height * (mountain_height + 1) // 2
    while low < high:
        mid = (low + high) // 2
        if can_finish(mid):
            high = mid
        else:
            low = mid + 1
    return low
