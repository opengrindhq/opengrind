def encode_string(s: str) -> str:
    out = []
    for ch in s:
        pos = ord(ch) - ord('a')
        if ch in 'aeiou':
            pos = (pos + 1) % 26
        else:
            pos = (pos - 1) % 26
        out.append(chr(pos + ord('a')))
    return ''.join(out)
