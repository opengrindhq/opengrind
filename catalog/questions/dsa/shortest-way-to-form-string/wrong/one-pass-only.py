def shortest_way(source: str, target: str) -> int:
    # Wrong on purpose: only checks whether target fits in one walk through source.
    letters = iter(source)
    if all(ch in letters for ch in target):
        return 1
    return -1
