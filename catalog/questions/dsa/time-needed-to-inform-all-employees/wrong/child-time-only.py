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
        for report in reports[boss]:
            # Mistake: charges the report's own wait instead of the manager's.
            queue.append((report, heard + inform_time[report]))
    return latest
