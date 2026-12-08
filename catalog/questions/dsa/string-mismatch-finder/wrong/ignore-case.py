def mismatches(s1: str, s2: str) -> list[int]:
    # Wrong on purpose: compares the lowercased strings, so a and A count as a match.
    a, b = s1.lower(), s2.lower()
    diffs = [i for i in range(len(a)) if a[i] != b[i]]
    return diffs if diffs else [-1]
