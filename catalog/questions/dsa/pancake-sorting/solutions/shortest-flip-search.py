from collections import deque


def pancake_sort(arr: list[int]) -> list[int]:
    start = tuple(arr)
    target = tuple(sorted(arr))
    # Breadth-first search over every arrangement the flips can reach, so the first route found is the shortest.
    parent = {start: None}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        for k in range(2, len(state) + 1):
            nxt = state[:k][::-1] + state[k:]
            if nxt in parent:
                continue
            parent[nxt] = (state, k)
            if nxt == target:
                flips = []
                cur = nxt
                while parent[cur] is not None:
                    prev, used = parent[cur]
                    flips.append(used)
                    cur = prev
                return flips[::-1]
            queue.append(nxt)
    return []
