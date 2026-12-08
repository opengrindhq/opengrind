def busy_student(start_time: list[int], end_time: list[int], query_time: int) -> int:
    # Wrong on purpose: only checks if the session has not yet ended.
    return sum(1 for e in end_time if query_time <= e)
