def largest_tree_root(parent: list[int]) -> int:
    # Wrong on purpose: on a tie, keeps the later root instead of the smaller one.
    count = {}
    for x in range(len(parent)):
        r = x
        while parent[r] != -1:
            r = parent[r]
        count[r] = count.get(r, 0) + 1
    best = None
    for r in sorted(count):
        if best is None or count[r] >= count[best]:
            best = r
    return best
