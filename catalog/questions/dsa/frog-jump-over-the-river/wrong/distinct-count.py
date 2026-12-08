def frog_river_cross(leaves: list[int], target: int) -> int:
    # Wrong on purpose: counts every distinct position, including those above target.
    seen = set()
    for second, position in enumerate(leaves):
        seen.add(position)
        if len(seen) == target:
            return second
    return -1
