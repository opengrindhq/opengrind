def minimum_time(time: list[int], total_trips: int) -> int:
    # Wrong on purpose: assumes the fastest bus makes every trip by itself.
    return min(time) * total_trips
