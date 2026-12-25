def encode_string(s: str) -> str:
    # Wrong on purpose: a and z are wrapped before the vowel rule is asked, so a becomes z and z becomes a.
    out = []
    for ch in s:
        place = ord(ch) - ord('a')
        if ch == 'a':
            moved = 25
        elif ch == 'z':
            moved = 0
        elif ch in 'aeiou':
            moved = (place + 1) % 26
        else:
            moved = (place - 1) % 26
        out.append(chr(moved + ord('a')))
    return ''.join(out)
