def thousand_separator(n: int) -> str:
    # Wrong on purpose: the groups of three are cut from the left.
    s = str(n)
    groups = []
    for start in range(0, len(s), 3):
        group = s[start:start + 3]
        groups.append(group)
    return ".".join(groups)
