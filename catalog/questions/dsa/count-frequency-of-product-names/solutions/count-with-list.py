def count_by_frequency(names: list[str]) -> list[list[str]]:
    groups = {}
    for name in set(names):
        c = names.count(name)
        groups.setdefault(c, []).append(name)
    return [sorted(groups[c]) for c in sorted(groups)]
