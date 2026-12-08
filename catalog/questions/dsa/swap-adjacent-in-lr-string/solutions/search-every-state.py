from collections import deque


def can_transform(start: str, result: str) -> bool:
    seen = {start}
    queue = deque([start])
    while queue:
        current = queue.popleft()
        if current == result:
            return True
        for i in range(len(current) - 1):
            pair = current[i:i + 2]
            if pair in ("XL", "RX"):
                # Swap the two neighbours and remember the new string.
                nxt = current[:i] + pair[::-1] + current[i + 2:]
                if nxt not in seen:
                    seen.add(nxt)
                    queue.append(nxt)
    return False
