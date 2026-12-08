def line_intersection(a: list[int], b: list[int], p: list[int], q: list[int]) -> list[float]:
    d1x, d1y = b[0] - a[0], b[1] - a[1]
    d2x, d2y = q[0] - p[0], q[1] - p[1]
    denom = d1x * d2y - d1y * d2x
    if denom == 0:
        return [-1.0, -1.0]
    # Step t along AB where it meets PQ, from the cross product of (P - A) with the PQ direction.
    t = ((p[0] - a[0]) * d2y - (p[1] - a[1]) * d2x) / denom
    return [a[0] + t * d1x, a[1] + t * d1y]
