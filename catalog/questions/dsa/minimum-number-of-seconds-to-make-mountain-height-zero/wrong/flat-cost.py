def min_number_of_seconds(mountain_height: int, worker_times: list[int]) -> int:
    # Wrong on purpose: each metre costs the worker's time once, so a block costs no more per metre than the first.
    low, high = 0, min(worker_times) * mountain_height
    while low < high:
        mid = (low + high) // 2
        cleared = sum(min(mid // time, mountain_height) for time in worker_times)
        if cleared >= mountain_height:
            high = mid
        else:
            low = mid + 1
    return low
