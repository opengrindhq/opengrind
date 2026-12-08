def add_rungs(rungs: list[int], dist: int) -> int:
    added = 0
    height = 0  # where the last rung (or the ground) sits
    for rung in rungs:
        gap = rung - height
        if gap > dist:
            # Climbs of at most dist need ceiling(gap / dist) - 1 rungs inside the gap: (gap - 1) // dist gives the same count.
            added += (gap - 1) // dist
        height = rung
    return added
