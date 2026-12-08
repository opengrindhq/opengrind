def total_fruit(fruits: list[int]) -> int:
    # Wrong on purpose: only ever walks from the first tree.
    kinds = set()
    best = 0
    for f in fruits:
        kinds.add(f)
        if len(kinds) > 2:
            break
        best += 1
    return best
