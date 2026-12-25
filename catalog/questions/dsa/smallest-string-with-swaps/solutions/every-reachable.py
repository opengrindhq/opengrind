from collections import deque


def smallest_string_with_swaps(s: str, pairs: list[list[int]]) -> str:
    seen = {s}
    queue = deque([s])
    best = s
    while queue:
        cur = queue.popleft()
        best = min(best, cur)
        found = []  # strings this one reaches first
        for a, b in pairs:
            chars = list(cur)
            chars[a], chars[b] = chars[b], chars[a]
            nxt = "".join(chars)
            if nxt not in seen:
                seen.add(nxt)
                queue.append(nxt)
                found.append(nxt)
    return best
