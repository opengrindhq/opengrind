def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: reports every edge, even where the height stays the same.
    out = []
    for x in sorted({edge for left, right, _ in buildings for edge in (left, right)}):
        height = max((h for left, right, h in buildings if left <= x < right), default=0)
        out.append([x, height])
    return out
