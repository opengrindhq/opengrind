def total_fruit(fruits: list[int]) -> int:
    # Wrong on purpose: when a third kind arrives, starts a new run at that tree and forgets the old one.
    kinds = set()
    run = 0
    best = 0
    for f in fruits:
        if f not in kinds and len(kinds) == 2:
            kinds = set()
            run = 0
        kinds.add(f)
        run += 1
        best = max(best, run)
    return best
