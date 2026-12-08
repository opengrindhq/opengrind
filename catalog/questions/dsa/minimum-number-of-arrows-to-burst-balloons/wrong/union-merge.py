def find_min_arrow_shots(points: list[list[int]]) -> int:
    # Wrong on purpose: merges overlapping spans into one, as if one arrow could reach all of them.
    arrows = 0
    reach = None
    for start, end in sorted(points):
        if reach is None or start > reach:
            arrows += 1
            reach = end
        else:
            reach = max(reach, end)
    return arrows
