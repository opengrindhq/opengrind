def nonzero_sums(keys: list[str], values: list[int]) -> list[str]:
    totals = {}
    for key, value in zip(keys, values):
        totals[key] = totals.get(key, 0) + value
    kept = []
    for name, total in totals.items():
        if total != 0:
            kept.append(name)
    return sorted(kept)
