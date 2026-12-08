def frog_river_cross(leaves: list[int], target: int) -> int:
    covered = [False] * (target + 1)
    remaining = target
    for second, position in enumerate(leaves):
        if 1 <= position <= target and not covered[position]:
            covered[position] = True
            remaining -= 1
            if remaining == 0:
                return second
    return -1
