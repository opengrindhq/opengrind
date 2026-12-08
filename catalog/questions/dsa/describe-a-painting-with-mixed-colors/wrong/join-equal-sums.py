def split_painting(segments: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: neighbouring pieces are joined whenever their sums match, even if the colors differ.
    change: dict[int, int] = {}
    for start, end, color in segments:
        change[start] = change.get(start, 0) + color
        change[end] = change.get(end, 0) - color
    points = sorted(change)
    painting = []
    total = 0
    for i in range(len(points) - 1):
        total += change[points[i]]
        if total <= 0:
            continue
        if painting and painting[-1][1] == points[i] and painting[-1][2] == total:
            painting[-1][1] = points[i + 1]
        else:
            painting.append([points[i], points[i + 1], total])
    return painting
