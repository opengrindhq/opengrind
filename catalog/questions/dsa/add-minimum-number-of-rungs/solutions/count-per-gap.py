def add_rungs(rungs: list[int], dist: int) -> int:
    added = 0
    height = 0  # where the last rung (or the ground) sits
    for rung in rungs:
        gap = rung - height
        if gap > dist:
            # The top of the gap already has a rung, so count the full climbs that end below it.
            need = (gap - 1) // dist
            added += need
        height = rung
    return added
