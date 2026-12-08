def group_anagrams(strs: list[str]) -> list[list[str]]:
    # Wrong on purpose: words with no anagram are treated as if they were not groups.
    groups: dict[str, list[str]] = {}
    for word in strs:
        groups.setdefault("".join(sorted(word)), []).append(word)
    return [group for group in groups.values() if len(group) > 1]
