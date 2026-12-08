from collections import deque


def can_measure_water(x: int, y: int, target: int) -> bool:
    start = (0, 0)
    seen = {start}
    queue = deque([start])
    while queue:
        a, b = queue.popleft()
        if a + b == target:
            return True
        pour_to_b = min(a, y - b)
        pour_to_a = min(b, x - a)
        moves = [
            (x, b),
            (a, y),
            (0, b),
            (a, 0),
            (a - pour_to_b, b + pour_to_b),
            (a + pour_to_a, b - pour_to_a),
        ]
        for state in moves:
            if state not in seen:
                seen.add(state)
                queue.append(state)
    return False
