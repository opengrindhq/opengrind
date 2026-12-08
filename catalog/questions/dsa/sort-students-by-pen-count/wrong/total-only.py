def sort_pairs(pairs: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: sort by total only, so tied pairs keep their input order.
    return sorted(pairs, key=lambda p: p[0] + p[1])
