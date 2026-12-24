def minimum_time(time: list[int], total_trips: int) -> int:
    # The fastest bus alone reaches the target by this time, so the answer is no larger.
    low, high = 1, min(time) * total_trips
    while low < high:
        mid = (low + high) // 2
        # A bus finishes one trip for each whole trip time that fits into mid.
        trips = sum(mid // trip_time for trip_time in time)
        if trips >= total_trips:
            high = mid  # mid is enough, so every later time is too; mid may still be the least
        else:
            low = mid + 1  # mid is too early, so every earlier time is too
    return low
