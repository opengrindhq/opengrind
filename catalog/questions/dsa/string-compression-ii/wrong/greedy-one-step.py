def get_length_of_optimal_compression(s: str, k: int) -> int:
    # Wrong on purpose: each step deletes the one letter that shortens the encoding most right now.
    def encoded(t: str) -> int:
        length, i = 0, 0
        while i < len(t):
            j = i
            while j < len(t) and t[j] == t[i]:
                j += 1
            length += 1 if j - i == 1 else 1 + len(str(j - i))
            i = j
        return length

    for _ in range(k):
        if not s:
            break
        pick = min(range(len(s)), key=lambda i: encoded(s[:i] + s[i + 1:]))
        s = s[:pick] + s[pick + 1:]
    return encoded(s)
