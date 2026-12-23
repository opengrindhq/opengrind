def find_min_arrow_shots(points: list[list[int]]) -> int:
    remaining = points
    arrows = 0
    while remaining:
        # Read every balloon left to find the one that ends first.
        first = min(remaining, key=lambda balloon: balloon[1])
        shot = first[1]
        burst = []
        kept = []
        for balloon in remaining:
            if balloon[0] <= shot <= balloon[1]:
                burst.append(balloon)
            else:
                kept.append(balloon)
        remaining = kept
        arrows += 1
    return arrows
