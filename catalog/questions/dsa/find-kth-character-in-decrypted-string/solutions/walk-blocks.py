def kth_character(s: str, k: int) -> str:
    before = 0  # characters of the decrypted string that come before this piece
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
        last = before + size  # the piece's last position
        if k <= last:
            inside = k - before - 1  # the piece's characters before position k
            place = inside % len(letters)
            return letters[place]
        before = last
    return ''
