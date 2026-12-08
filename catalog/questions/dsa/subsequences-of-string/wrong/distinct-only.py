def subsequences(s: str) -> list[str]:
    # Wrong on purpose: drops repeated strings, though repeated letters give separate subsequences.
    found = set()
    n = len(s)
    for mask in range(1, 1 << n):
        found.add(''.join(s[i] for i in range(n) if mask >> i & 1))
    return list(found)
