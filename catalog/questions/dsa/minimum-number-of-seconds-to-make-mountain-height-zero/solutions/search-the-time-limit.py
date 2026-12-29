from math import isqrt


def min_number_of_seconds(mountain_height: int, worker_times: list[int]) -> int:
    def most_metres(seconds: int, time: int) -> int:
        # The largest block x with time * (1 + 2 + ... + x) <= seconds. The block's cost depends on its
        # triangular total, so take the largest x whose triangular number fits in seconds // time.
        budget = seconds // time
        if budget >= mountain_height * (mountain_height + 1) // 2:
            return mountain_height
        return min(mountain_height, (isqrt(8 * budget + 1) - 1) // 2)

    def metres_cleared(seconds: int) -> int:
        # The metres the crew clears by then. Stops early once they cover the mountain.
        total = 0
        for time in worker_times:
            total += most_metres(seconds, time)
            if total >= mountain_height:
                break
        return total

    # The fastest worker clearing the whole mountain alone is always enough.
    low, high = 0, min(worker_times) * mountain_height * (mountain_height + 1) // 2
    while low < high:
        mid = (low + high) // 2
        cleared = metres_cleared(mid)
        if cleared >= mountain_height:
            high = mid  # mid is enough, so every later second is too; mid may still be the least
        else:
            low = mid + 1  # mid is too early, so every earlier second is too
    return low
