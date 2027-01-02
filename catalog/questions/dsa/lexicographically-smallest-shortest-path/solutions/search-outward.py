from collections import deque

STEPS = [('E', 1, 0), ('N', 0, 1), ('S', 0, -1), ('W', -1, 0)]


def end_of(route):
    return route.count('E') - route.count('W'), route.count('N') - route.count('S')


def shortest_route(moves: str) -> str:
    x, y = end_of(moves)
    waiting = deque([''])
    found = {(0, 0)}
    while waiting:
        route = waiting.popleft()
        cx, cy = end_of(route)
        if cx == x and cy == y:
            return route
        for letter, dx, dy in STEPS:
            cell = (cx + dx, cy + dy)
            if cell not in found:
                found.add(cell)
                waiting.append(route + letter)
    return ''
