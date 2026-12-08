def is_rectangle_overlap(rec1: list[int], rec2: list[int]) -> bool:
    # Wrong on purpose: only looks for a corner of one rectangle strictly inside the other.
    def corners(r):
        return [(r[0], r[1]), (r[0], r[3]), (r[2], r[1]), (r[2], r[3])]

    def inside(px, py, r):
        return r[0] < px < r[2] and r[1] < py < r[3]

    return any(inside(x, y, rec2) for x, y in corners(rec1)) or any(inside(x, y, rec1) for x, y in corners(rec2))
