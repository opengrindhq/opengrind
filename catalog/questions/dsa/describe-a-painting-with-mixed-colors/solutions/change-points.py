def split_painting(segments: list[list[int]]) -> list[list[int]]:
    # change[x]: how the sum of the colors covering the number line changes when it reaches position x.
    change: dict[int, int] = {}
    for start, end, color in segments:
        change[start] = change.get(start, 0) + color
        change[end] = change.get(end, 0) - color
    points = sorted(change)
    painting = []
    total = 0
    # The set of colors cannot change between two neighbouring change points, so each gap between them is one piece.
    for i in range(len(points) - 1):
        total += change[points[i]]
        if total > 0:
            painting.append([points[i], points[i + 1], total])
    return painting
