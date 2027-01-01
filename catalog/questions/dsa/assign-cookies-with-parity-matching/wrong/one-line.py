def max_matched(g: list[int], s: list[int]) -> int:
    # Wrong on purpose: keeps even and odd children in one line, so a child nobody can feed blocks the rest.
    needs = sorted(g)
    sizes = sorted(s)
    child = 0
    for size in sizes:
        if child == len(needs):
            break
        need = needs[child]
        if size >= need and size % 2 == need % 2:
            child += 1
    return child
