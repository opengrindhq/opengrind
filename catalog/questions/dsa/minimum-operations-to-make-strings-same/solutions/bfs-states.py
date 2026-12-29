from collections import deque


def min_operations(initial: str, target: str) -> int:
    if sorted(initial) != sorted(target):
        return -1
    n = len(initial)
    dist = {initial: 0}
    queue = deque([initial])
    while queue:
        cur = queue.popleft()
        moves = dist[cur]
        if cur == target:
            return moves
        farther = moves + 1  # what a new string costs when reached from here
        blank = cur.index('_')
        for step in (-2, -1, 1, 2):
            j = blank + step
            if j < 0 or j >= n:
                continue
            land = cur[j]
            if abs(step) == 2:
                over = cur[blank + step // 2]
                if over == land:  # a jump needs two different letters
                    continue
            s = list(cur)
            s[blank], s[j] = s[j], s[blank]
            nxt = ''.join(s)
            if nxt not in dist:
                dist[nxt] = farther
                queue.append(nxt)
    return -1
