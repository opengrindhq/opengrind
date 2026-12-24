from collections import deque


def min_swaps_couples(row: list[int]) -> int:
    start = tuple(row)
    dist = {start: 0}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        swaps = dist[state]
        # The partner of person p is p ^ 1, since couple c is people 2c and 2c + 1.
        settled = all(state[seat + 1] == state[seat] ^ 1 for seat in range(0, len(state), 2))
        if settled:
            return swaps
        # Try every swap of two seats from this row.
        for i in range(len(state)):
            for j in range(i + 1, len(state)):
                nxt = list(state)
                nxt[i], nxt[j] = nxt[j], nxt[i]
                nxt = tuple(nxt)
                if nxt not in dist:
                    dist[nxt] = swaps + 1
                    queue.append(nxt)
    return -1
