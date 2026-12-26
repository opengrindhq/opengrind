def busy_student(start_time: list[int], end_time: list[int], query_time: int) -> int:
    # Wrong on purpose: leaves out the start minute and the finish minute.
    count = 0
    for start, end in zip(start_time, end_time):
        if start < query_time < end:
            count += 1
    return count
