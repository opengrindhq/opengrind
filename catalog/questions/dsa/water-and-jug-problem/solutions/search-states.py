from collections import deque


def can_measure_water(x: int, y: int, target: int) -> bool:
    # A state is how much water stands in each jug.
    seen = {(0, 0)}
    queue = deque([(0, 0)])
    while queue:
        in_x, in_y = queue.popleft()
        total = in_x + in_y
        if total == target:
            return True
        x_to_y = min(in_x, y - in_y)
        y_to_x = min(in_y, x - in_x)
        moves = [
            (x, in_y),
            (in_x, y),
            (0, in_y),
            (in_x, 0),
            (in_x - x_to_y, in_y + x_to_y),
            (in_x + y_to_x, in_y - y_to_x),
        ]
        added = 0
        for state in moves:
            if state not in seen:
                seen.add(state)
                queue.append(state)
                added += 1
    return False
