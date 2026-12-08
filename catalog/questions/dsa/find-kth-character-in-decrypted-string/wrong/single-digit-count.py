def kth_character(s: str, k: int) -> str:
    # Wrong on purpose: reads each count as a single digit.
    total = 0
    i, n = 0, len(s)
    while i < n:
        j = i
        while j < n and s[j].isalpha():
            j += 1
        sub = s[i:j]
        count = int(s[j])
        i = j + 1
        block = len(sub) * count
        if k <= total + block:
            return sub[(k - total - 1) % len(sub)]
        total += block
    return ''
