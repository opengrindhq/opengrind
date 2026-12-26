def add_rungs(rungs: list[int], dist: int) -> int:
    # Wrong on purpose: counts every full climb in a gap, even one that ends on the rung already there.
    added = 0
    height = 0
    for rung in rungs:
        gap = rung - height
        need = gap // dist
        added += need
        height = rung
    return added
