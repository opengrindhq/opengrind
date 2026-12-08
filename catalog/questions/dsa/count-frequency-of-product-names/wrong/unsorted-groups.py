def count_by_frequency(names: list[str]) -> list[list[str]]:
    # Wrong on purpose: groups come out in the order their count was first seen, not sorted by count.
    counts = {}
    for name in names:
        counts[name] = counts.get(name, 0) + 1
    groups = {}
    for name, c in counts.items():
        groups.setdefault(c, []).append(name)
    return [sorted(group) for group in groups.values()]
