from collections import deque


def min_max_latency(capacities: list[int], loads: list[int]) -> int:
    n = len(capacities)
    excess = [max(0, loads[i] - capacities[i]) for i in range(n)]
    spare = [max(0, capacities[i] - loads[i]) for i in range(n)]

    def feasible(limit: int) -> bool:
        needs = deque()  # [server, units still to place], earliest server first
        free = deque()   # [server, units still free], earliest server first
        for p in range(n):
            if needs and needs[0][0] + limit < p:
                return False
            while free and free[0][0] + limit < p:
                free.popleft()
            if excess[p] > 0:
                left = excess[p]
                while left > 0 and free:
                    take = min(left, free[0][1])
                    free[0][1] -= take
                    left -= take
                    if free[0][1] == 0:
                        free.popleft()
                if left > 0:
                    needs.append([p, left])
            if spare[p] > 0:
                left = spare[p]
                while left > 0 and needs:
                    take = min(left, needs[0][1])
                    needs[0][1] -= take
                    left -= take
                    if needs[0][1] == 0:
                        needs.popleft()
                if left > 0:
                    free.append([p, left])
        return not needs

    if not feasible(n - 1):
        return -1
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if feasible(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
