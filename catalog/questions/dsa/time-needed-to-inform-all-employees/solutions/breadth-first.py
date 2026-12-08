from collections import deque


def num_of_minutes(n: int, head_id: int, manager: list[int], inform_time: list[int]) -> int:
    reports = [[] for _ in range(n)]
    for employee, boss in enumerate(manager):
        if boss != -1:
            reports[boss].append(employee)
    latest = 0
    queue = deque([(head_id, 0)])
    while queue:
        boss, heard = queue.popleft()
        latest = max(latest, heard)
        passed_on = heard + inform_time[boss]
        for report in reports[boss]:
            queue.append((report, passed_on))
    return latest
