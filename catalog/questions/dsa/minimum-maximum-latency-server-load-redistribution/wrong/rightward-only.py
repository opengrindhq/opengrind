from collections import deque


def min_max_latency(capacities: list[int], loads: list[int]) -> int:
    # Wrong on purpose: load only moves rightward, so spare room on the left is never used.
    n = len(capacities)
    excess = [max(0, loads[i] - capacities[i]) for i in range(n)]
    spare = [max(0, capacities[i] - loads[i]) for i in range(n)]

    def feasible(limit: int) -> bool:
        needs = deque()
        for p in range(n):
            if needs and needs[0][0] + limit < p:
                return False
            if excess[p] > 0:
                needs.append([p, excess[p]])
            left = spare[p]
            while left > 0 and needs:
                take = min(left, needs[0][1])
                needs[0][1] -= take
                left -= take
                if needs[0][1] == 0:
                    needs.popleft()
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
