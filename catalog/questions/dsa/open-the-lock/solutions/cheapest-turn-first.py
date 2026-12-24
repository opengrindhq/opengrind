import heapq


def open_lock(deadends: list[str], target: str) -> int:
    blocked = set(deadends)
    if "0000" in blocked:
        return -1
    best = {"0000": 0}
    heap = [(0, "0000")]
    while heap:
        cost, code = heapq.heappop(heap)
        if code == target:
            return cost
        if cost > best[code]:
            continue  # a cheaper route to this code was already found
        for wheel in range(4):
            for step in (1, 9):  # one turn up, or one turn down (9 steps up, wrapping past 0)
                nxt = code[:wheel] + str((int(code[wheel]) + step) % 10) + code[wheel + 1:]
                if nxt not in blocked and cost + 1 < best.get(nxt, float("inf")):
                    best[nxt] = cost + 1
                    heapq.heappush(heap, (cost + 1, nxt))
    return -1
