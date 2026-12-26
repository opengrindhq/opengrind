def busy_student(start_time: list[int], end_time: list[int], query_time: int) -> int:
    # Wrong on purpose: never checks that the session has started.
    count = 0
    for end in end_time:
        if query_time <= end:
            count += 1
    return count
