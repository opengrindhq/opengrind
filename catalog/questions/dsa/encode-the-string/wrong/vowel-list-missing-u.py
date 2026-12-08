def encode_string(s: str) -> str:
    # Wrong on purpose: the vowel list leaves out u.
    out = []
    for ch in s:
        pos = ord(ch) - ord('a')
        if ch in 'aeio':
            pos = (pos + 1) % 26
        else:
            pos = (pos - 1) % 26
        out.append(chr(pos + ord('a')))
    return ''.join(out)
