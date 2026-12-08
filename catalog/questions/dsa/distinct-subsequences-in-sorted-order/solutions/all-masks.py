def distinct_subsequences_sorted(s: str) -> list[str]:
    n = len(s)
    found = set()
    for mask in range(1 << n):
        found.add(''.join(s[i] for i in range(n) if mask >> i & 1))
    return sorted(found)
