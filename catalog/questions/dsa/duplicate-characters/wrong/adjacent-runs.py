def duplicate_characters(s: str) -> list[str]:
    # Wrong on purpose: only counts runs of the same character sitting next to each other.
    result = []
    i = 0
    n = len(s)
    while i < n:
        j = i
        while j < n and s[j] == s[i]:
            j += 1
        if j - i > 1:
            result.append(f"{s[i]} {j - i}")
        i = j
    return result
