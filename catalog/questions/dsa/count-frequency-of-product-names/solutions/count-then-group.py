def count_by_frequency(names: list[str]) -> list[list[str]]:
    counts = {}
    for name in names:
        counts[name] = counts.get(name, 0) + 1
    groups = {}
    for name, c in counts.items():
        groups.setdefault(c, []).append(name)
    return [sorted(groups[c]) for c in sorted(groups)]
