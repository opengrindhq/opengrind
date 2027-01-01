def frog_river_cross(leaves: list[int], target: int) -> int:
    latest = 0
    for position in range(1, target + 1):
        first = -1  # the second the first leaf lands on this position
        for second, leaf in enumerate(leaves):
            if leaf == position:
                first = second
                break
        if first == -1:
            return -1
        latest = max(latest, first)
    return latest
