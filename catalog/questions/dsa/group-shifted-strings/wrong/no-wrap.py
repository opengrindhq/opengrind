def group_shifted(strings):
    # Wrong on purpose: measures steps without wrapping from z back to a.
    groups = {}
    for word in strings:
        key = tuple(ord(ch) - ord(word[0]) for ch in word)
        groups.setdefault(key, []).append(word)
    return list(groups.values())
