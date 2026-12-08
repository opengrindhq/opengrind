def busy_student(start_time: list[int], end_time: list[int], query_time: int) -> int:
    # Wrong on purpose: checks strict inequality instead of inclusive endpoints.
    return sum(1 for s, e in zip(start_time, end_time) if s < query_time < e)
