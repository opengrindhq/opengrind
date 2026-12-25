def encode_string(s: str) -> str:
    # Wrong on purpose: the vowel list leaves out u.
    out = []
    for ch in s:
        place = ord(ch) - ord('a')
        if ch in 'aeio':
            moved = (place + 1) % 26
        else:
            moved = (place - 1) % 26
        out.append(chr(moved + ord('a')))
    return ''.join(out)
