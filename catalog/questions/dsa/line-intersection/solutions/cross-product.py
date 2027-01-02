def line_intersection(a: list[int], b: list[int], p: list[int], q: list[int]) -> list[float]:
    abx, aby = b[0] - a[0], b[1] - a[1]
    pqx, pqy = q[0] - p[0], q[1] - p[1]
    apx, apy = p[0] - a[0], p[1] - a[1]
    # How far off PQ the walk starts, and how much of that one step of AB closes.
    off = cross(apx, apy, pqx, pqy)
    closes = cross(abx, aby, pqx, pqy)
    if closes == 0:
        return [-1.0, -1.0]
    steps = off / closes
    x, y = a[0] + steps * abx, a[1] + steps * aby
    return [x, y]


def cross(ux: int, uy: int, vx: int, vy: int) -> int:
    """Twice the area of the triangle between two arrows, with a sign for the side."""
    return ux * vy - uy * vx
