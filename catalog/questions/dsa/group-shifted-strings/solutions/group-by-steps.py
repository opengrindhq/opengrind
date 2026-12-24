def group_shifted(strings: list[str]) -> list[list[str]]:
    groups: dict[tuple[int, ...], list[str]] = {}
    for word in strings:
        start = ord(word[0]) - ord("a")
        steps = []
        for ch in word:
            place = ord(ch) - ord("a")
            gap = place - start
            step = gap % 26  # a gap below zero passed z, and % 26 adds 26 to it
            steps.append(step)
        key = tuple(steps)  # a list can't be a dictionary key, a tuple can
        groups.setdefault(key, []).append(word)
    return list(groups.values())
