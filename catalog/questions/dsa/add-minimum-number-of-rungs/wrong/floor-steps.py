def add_rungs(rungs: list[int], dist: int) -> int:
    # Wrong on purpose: counts the full climbs that fit in each gap, so a gap that divides evenly costs one rung too many.
    added = 0
    height = 0
    for rung in rungs:
        added += (rung - height) // dist
        height = rung
    return added
