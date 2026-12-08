def round_robin_ranking(companies: list[list[int]]) -> list[int]:
    # Wrong on purpose: zip stops at the shortest company, dropping the rest.
    lists = [sorted(c, reverse=True) for c in companies]
    out = []
    for turn in zip(*lists):
        out.extend(turn)
    return out
