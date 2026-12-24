def custom_sort_string(order: str, s: str) -> str:
    rank = {ch: i for i, ch in enumerate(order)}
    last = len(order)
    ranked = []
    for ch in s:
        # A letter that order never mentions ranks after every letter it does.
        r = rank.get(ch, last)
        ranked.append((r, ch))
    by_rank = sorted(ranked, key=lambda pair: pair[0])
    return "".join(ch for _, ch in by_rank)
