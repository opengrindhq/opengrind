from itertools import product


def can_color(n: int, edges: list[list[int]], m: int) -> bool:
    for color in product(range(m), repeat=n):  # color[v] is the color of vertex v
        # The first edge found with one color at both ends, if there is one.
        clash = next(([a, b] for a, b in edges if color[a] == color[b]), None)
        if clash is None:
            return True
    return False
