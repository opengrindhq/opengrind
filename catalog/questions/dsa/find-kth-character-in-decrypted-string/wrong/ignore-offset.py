def kth_character(s: str, k: int) -> str:
    # Wrong on purpose: indexes into the piece from its start, ignoring the characters before it.
    total = 0
    i, n = 0, len(s)
    while i < n:
        j = i
        while j < n and s[j].isalpha():
            j += 1
        sub = s[i:j]
        e = j
        while e < n and s[e].isdigit():
            e += 1
        count = int(s[j:e])
        i = e
        block = len(sub) * count
        if k <= total + block:
            return sub[(k - 1) % len(sub)]
        total += block
    return ''
