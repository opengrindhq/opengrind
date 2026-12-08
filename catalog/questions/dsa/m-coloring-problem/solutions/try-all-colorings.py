from itertools import product


def can_color(n: int, edges: list[list[int]], m: int) -> bool:
    for colors in product(range(m), repeat=n):
        if all(colors[a] != colors[b] for a, b in edges):
            return True
    return False
