from collections import deque


def num_of_minutes(n: int, head_id: int, manager: list[int], inform_time: list[int]) -> int:
    reports = [[] for _ in range(n)]
    for employee, boss in enumerate(manager):
        if boss != -1:
            reports[boss].append(employee)
    latest = 0
    pending = deque([(head_id, 0)])
    while pending:
        boss, heard = pending.popleft()
        latest = max(latest, heard)
        wait = inform_time[boss]
        passed_on = heard + wait
        for report in reports[boss]:
            pending.append((report, passed_on))
    return latest
