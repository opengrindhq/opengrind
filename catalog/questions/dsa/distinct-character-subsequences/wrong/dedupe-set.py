def distinct_char_subsequences(s: str) -> list[str]:
    # Wrong on purpose: keeps each distinct text once, dropping repeats from different positions.
    found = set()
    n = len(s)
    for mask in range(1, 1 << n):
        chars = [s[i] for i in range(n) if (mask >> i) & 1]
        if len(set(chars)) == len(chars):
            found.add("".join(chars))
    return list(found)
