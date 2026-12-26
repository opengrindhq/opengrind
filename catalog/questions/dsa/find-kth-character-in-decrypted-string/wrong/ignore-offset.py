def kth_character(s: str, k: int) -> str:
    # Wrong on purpose: counts every character before position k, not only those of the piece.
    before = 0
    i, n = 0, len(s)
    while i < n:
        j = i
        while j < n and s[j].isalpha():
            j += 1
        letters = s[i:j]
        e = j
        while e < n and s[e].isdigit():
            e += 1
        count = int(s[j:e])
        i = e
        size = len(letters) * count
        last = before + size
        if k <= last:
            inside = k - 1
            place = inside % len(letters)
            return letters[place]
        before = last
    return ''
