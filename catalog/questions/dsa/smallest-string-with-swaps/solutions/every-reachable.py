from collections import deque


def smallest_string_with_swaps(s: str, pairs: list[list[int]]) -> str:
    seen = {s}
    queue = deque([s])
    best = s
    while queue:
        cur = queue.popleft()
        if cur < best:
            best = cur
        for a, b in pairs:
            if cur[a] != cur[b]:
                chars = list(cur)
                chars[a], chars[b] = chars[b], chars[a]
                nxt = "".join(chars)
                if nxt not in seen:
                    seen.add(nxt)
                    queue.append(nxt)
    return best
