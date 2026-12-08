from collections import deque


def smallest_binary_multiple(n: int) -> str:
    start = 1 % n
    parent = {start: None}
    digit = {start: '1'}
    queue = deque([start])
    while 0 not in parent:
        r = queue.popleft()
        for d in (0, 1):
            nr = (10 * r + d) % n
            if nr not in parent:
                parent[nr] = r
                digit[nr] = str(d)
                queue.append(nr)
    out = []
    r = 0
    while r is not None:
        out.append(digit[r])
        r = parent[r]
    return ''.join(reversed(out))
