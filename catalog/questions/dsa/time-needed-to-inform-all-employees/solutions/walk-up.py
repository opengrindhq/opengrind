def num_of_minutes(n: int, head_id: int, manager: list[int], inform_time: list[int]) -> int:
    latest = 0
    for employee in range(n):
        total = 0
        boss = employee
        while manager[boss] != -1:
            boss = manager[boss]
            wait = inform_time[boss]
            total += wait
        latest = max(latest, total)
    return latest
