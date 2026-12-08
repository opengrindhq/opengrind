def find_the_difference(s: str, t: str) -> str:
    # Wrong on purpose: the scan stops at the end of s and never looks past it at the last letter of t.
    a, b = sorted(s), sorted(t)
    for i in range(len(a)):
        if a[i] != b[i]:
            return b[i]
    return ""
