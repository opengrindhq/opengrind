from collections import deque


def min_moves(target: int, max_doubles: int) -> int:
    # dist[used][value] is the fewest moves to show value after that many doublings.
    dist = [{} for _ in range(max_doubles + 1)]
    dist[0][1] = 0
    queue = deque([(1, 0)])
    while queue:
        value, used = queue.popleft()
        moves = dist[used][value]
        if value == target:
            return moves
        added = value + 1
        doubled = value * 2
        if added <= target and added not in dist[used]:
            dist[used][added] = moves + 1
            queue.append((added, used))
        if used < max_doubles and doubled <= target and doubled not in dist[used + 1]:
            dist[used + 1][doubled] = moves + 1
            queue.append((doubled, used + 1))
    return -1
