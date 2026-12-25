def duplicate_characters(s: str) -> list[str]:
    # Wrong on purpose: counts only copies that sit side by side, one group at a time.
    result = []
    i = 0
    n = len(s)
    while i < n:
        ch = s[i]
        j = i
        while j < n and s[j] == ch:
            j += 1
        length = j - i
        if length > 1:
            result.append(f"{ch} {length}")
        i = j
    return result
