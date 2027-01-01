def split_painting(segments: list[list[int]]) -> list[list[int]]:
    # change[x]: how the sum of the colors covering the number line changes when it reaches position x.
    change: dict[int, int] = {}
    for start, end, color in segments:
        change[start] = change.get(start, 0) + color
        change[end] = change.get(end, 0) - color
    points = sorted(change.items())
    painting = []
    total = 0
    # The set of colors cannot change between two neighbouring points, so each stretch between them is one piece or bare.
    for i in range(len(points) - 1):
        left, delta = points[i]
        right = points[i + 1][0]
        total += delta
        if total > 0:
            painting.append([left, right, total])
    return painting
