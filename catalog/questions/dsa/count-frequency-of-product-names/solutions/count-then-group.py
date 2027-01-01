def count_by_frequency(names: list[str]) -> list[list[str]]:
    counts = {}
    for name in names:
        counts[name] = counts.get(name, 0) + 1
    groups = {}
    for name, count in counts.items():
        groups.setdefault(count, []).append(name)
    result = []
    for count in sorted(groups):
        result.append(sorted(groups[count]))
    return result
