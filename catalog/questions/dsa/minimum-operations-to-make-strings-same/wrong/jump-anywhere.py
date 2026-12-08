from collections import deque


def min_operations(initial: str, target: str) -> int:
    # Wrong on purpose: every two-place jump is allowed, ignoring the rule about the character in between.
    if sorted(initial) != sorted(target):
        return -1
    n = len(initial)
    dist = {initial: 0}
    queue = deque([initial])
    while queue:
        cur = queue.popleft()
        if cur == target:
            return dist[cur]
        blank = cur.index('_')
        for step in (-2, -1, 1, 2):
            j = blank + step
            if j < 0 or j >= n:
                continue
            s = list(cur)
            s[blank], s[j] = s[j], s[blank]
            nxt = ''.join(s)
            if nxt not in dist:
                dist[nxt] = dist[cur] + 1
                queue.append(nxt)
    return -1
