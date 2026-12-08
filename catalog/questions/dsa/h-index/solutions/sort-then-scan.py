def h_index(citations: list[int]) -> int:
    ranked = sorted(citations, reverse=True)
    h = 0
    for position, count in enumerate(ranked, 1):
        if count >= position:
            h = position
    return h
