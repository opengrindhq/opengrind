def group_anagrams(strs: list[str]) -> list[list[str]]:
    # Wrong on purpose: groups by which letters appear, ignoring how often each one does.
    groups: dict[str, list[str]] = {}
    for word in strs:
        groups.setdefault("".join(sorted(set(word))), []).append(word)
    return list(groups.values())
