def num_of_minutes(n: int, head_id: int, manager: list[int], inform_time: list[int]) -> int:
    latest = 0
    for employee in range(n):
        total = 0
        boss = manager[employee]
        while boss != -1:
            total += inform_time[boss]
            boss = manager[boss]
        latest = max(latest, total)
    return latest
