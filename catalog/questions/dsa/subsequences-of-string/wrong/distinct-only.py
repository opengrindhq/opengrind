def subsequences(s: str) -> list[str]:
    # Wrong on purpose: a set holds each string once, though different positions can spell the same string.
    found = set()
    n = len(s)
    for mask in range(1, 1 << n):
        found.add(''.join(s[i] for i in range(n) if mask >> i & 1))
    return list(found)
