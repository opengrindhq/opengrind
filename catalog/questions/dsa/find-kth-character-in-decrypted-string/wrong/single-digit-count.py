def kth_character(s: str, k: int) -> str:
    # Wrong on purpose: reads each count as a single digit.
    before = 0
    i, n = 0, len(s)
    while i < n:
        j = i
        while j < n and s[j].isalpha():
            j += 1
        letters = s[i:j]
        count = int(s[j])
        i = j + 1
        size = len(letters) * count
        last = before + size
        if k <= last:
            inside = k - before - 1
            place = inside % len(letters)
            return letters[place]
        before = last
    return ''
