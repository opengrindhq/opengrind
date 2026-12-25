def encode_string(s: str) -> str:
    out = []
    for ch in s:
        place = ord(ch) - ord('a')
        if ch in 'aeiou':
            moved = (place + 1) % 26
        else:
            moved = (place - 1) % 26
        out.append(chr(moved + ord('a')))
    return ''.join(out)
