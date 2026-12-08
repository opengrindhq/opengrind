def group_shifted(strings):
    # Wrong on purpose: keys only on the length and the step from the first letter to the last.
    groups = {}
    for word in strings:
        key = (len(word), (ord(word[-1]) - ord(word[0])) % 26)
        groups.setdefault(key, []).append(word)
    return list(groups.values())
