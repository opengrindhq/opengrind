from collections import deque


def min_swaps_couples(row: list[int]) -> int:
    start = tuple(row)
    dist = {start: 0}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        seat_of = {person: seat for seat, person in enumerate(state)}
        if all(seat_of[2 * c] // 2 == seat_of[2 * c + 1] // 2 for c in range(len(state) // 2)):
            return dist[state]
        # Try every swap of two seats from this row.
        for i in range(len(state)):
            for j in range(i + 1, len(state)):
                nxt = list(state)
                nxt[i], nxt[j] = nxt[j], nxt[i]
                nxt = tuple(nxt)
                if nxt not in dist:
                    dist[nxt] = dist[state] + 1
                    queue.append(nxt)
    return -1
