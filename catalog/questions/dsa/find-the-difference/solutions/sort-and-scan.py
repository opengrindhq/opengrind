def find_the_difference(s: str, t: str) -> str:
    a, b = sorted(s), sorted(t)
    for i in range(len(a)):
        if a[i] != b[i]:
            return b[i]
    # If the sorted lists agree on every position of s, the extra letter sorts last.
    return b[-1]
