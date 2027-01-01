def count_by_frequency(names: list[str]) -> list[list[str]]:
    counts = {}
    for name in names:
        counts[name] = counts.get(name, 0) + 1
    groups = {}
    for unique, count in counts.items():
        groups.setdefault(count, []).append(unique)
    result = []
    for times in sorted(groups):
        result.append(sorted(groups[times]))
    return result
