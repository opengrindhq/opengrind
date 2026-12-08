def thousand_separator(n: int) -> str:
    # Wrong on purpose: the digits are cut into groups of three from the left.
    s = str(n)
    groups = [s[i:i + 3] for i in range(0, len(s), 3)]
    return ".".join(groups)
