def busy_student(start_time: list[int], end_time: list[int], query_time: int) -> int:
    count = 0
    for s, e in zip(start_time, end_time):
        if s <= query_time <= e:
            count += 1
    return count
