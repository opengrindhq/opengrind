def distinct_subsequences_sorted(s: str) -> list[str]:
    n = len(s)
    found = set()
    for mask in range(1 << n):
        # Digit i of the mask says whether to keep the letter at position i.
        keep = [mask >> i & 1 for i in range(n)]
        text = ''
        for i in range(n):
            if keep[i]:
                text += s[i]
        found.add(text)
    return sorted(found)
