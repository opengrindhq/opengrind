def group_anagrams(strs: list[str]) -> list[list[str]]:
    groups: dict[tuple[int, ...], list[str]] = {}
    for word in strs:
        counts = [0] * 26
        for ch in word:
            counts[ord(ch) - ord("a")] += 1
        key = tuple(counts)  # a list can't be a dictionary key, a tuple can
        groups.setdefault(key, []).append(word)
    return list(groups.values())
