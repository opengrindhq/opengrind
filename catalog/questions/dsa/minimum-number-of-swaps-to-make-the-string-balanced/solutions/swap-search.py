from collections import deque


def min_swaps(s: str) -> int:
    # Breadth-first search over every string that swaps can reach. The first balanced one found is the fewest swaps.
    def balanced(t):
        depth = 0
        for c in t:
            depth += 1 if c == "[" else -1
            if depth < 0:
                return False
        return depth == 0

    seen = {s}
    queue = deque([(s, 0)])
    while queue:
        t, swaps = queue.popleft()
        if balanced(t):
            return swaps
        for i in range(len(t)):
            for j in range(i + 1, len(t)):
                if t[i] != t[j]:
                    u = list(t)
                    u[i], u[j] = u[j], u[i]
                    u = "".join(u)
                    if u not in seen:
                        seen.add(u)
                        queue.append((u, swaps + 1))
    return -1
