from collections import deque


def shortest_knight_path(size: int, start: list[int], target: list[int]) -> int:
    # Wrong on purpose: only the flat two-dimensional knight moves, so the third axis never changes.
    if start == target:
        return 0
    moves = []
    for a in range(2):
        for b in range(2):
            if a != b:
                for sa in (2, -2):
                    for sb in (1, -1):
                        d = [0, 0, 0]
                        d[a] = sa
                        d[b] = sb
                        moves.append(tuple(d))
    goal = tuple(target)
    dist = {tuple(start): 0}
    queue = deque([tuple(start)])
    while queue:
        cur = queue.popleft()
        for dx, dy, dz in moves:
            nxt = (cur[0] + dx, cur[1] + dy, cur[2] + dz)
            if min(nxt) < 0 or max(nxt) >= size or nxt in dist:
                continue
            dist[nxt] = dist[cur] + 1
            if nxt == goal:
                return dist[nxt]
            queue.append(nxt)
    return -1
