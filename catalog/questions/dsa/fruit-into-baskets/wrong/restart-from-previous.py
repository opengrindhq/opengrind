def total_fruit(fruits: list[int]) -> int:
    # Wrong on purpose: when a third kind arrives, keeps only the one tree just before it, not the whole block of its kind.
    kinds = set()
    run = 0
    best = 0
    prev = None
    for f in fruits:
        if f not in kinds and len(kinds) == 2:
            kinds = {prev}
            run = 1
        kinds.add(f)
        run += 1
        best = max(best, run)
        prev = f
    return best
