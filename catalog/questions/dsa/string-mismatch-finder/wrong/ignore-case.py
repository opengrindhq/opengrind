def mismatches(s1: str, s2: str) -> list[int]:
    # Wrong on purpose: compares the lowercased strings, so a and A count as a match.
    low1, low2 = s1.lower(), s2.lower()
    diffs = []
    for i in range(len(low1)):
        if low1[i] != low2[i]:
            diffs.append(i)
    return diffs if diffs else [-1]
