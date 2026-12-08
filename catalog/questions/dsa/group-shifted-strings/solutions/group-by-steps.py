def group_shifted(strings):
    groups = {}
    for word in strings:
        key = tuple((ord(ch) - ord(word[0])) % 26 for ch in word)
        groups.setdefault(key, []).append(word)
    return list(groups.values())
