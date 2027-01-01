def count_by_frequency(names: list[str]) -> list[list[str]]:
    distinct = list(dict.fromkeys(names))  # each name once, in the order first seen
    groups = {}
    for name in distinct:
        count = names.count(name)  # reads the whole list
        groups.setdefault(count, []).append(name)
    result = []
    for times in sorted(groups):
        result.append(sorted(groups[times]))
    return result
