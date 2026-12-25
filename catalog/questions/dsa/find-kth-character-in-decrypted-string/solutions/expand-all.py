def kth_character(s: str, k: int) -> str:
    parts = []
    i, n = 0, len(s)
    while i < n:
        j = i
        while j < n and s[j].isalpha():
            j += 1
        e = j
        while e < n and s[e].isdigit():
            e += 1
        parts.append(s[i:j] * int(s[j:e]))
        i = e
    text = ''.join(parts)
    return text[k - 1]
