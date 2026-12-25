def count_days(days: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: adds up every meeting's length, so a day inside two meetings is counted twice.
    covered = 0
    for start, end in meetings:
        covered += end - start + 1
    return days - covered
