def count_days(days: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: adds up every meeting's length, so a day inside two meetings is counted twice.
    booked = sum(end - start + 1 for start, end in meetings)
    return days - booked
