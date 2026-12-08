def encode_string(s: str) -> str:
    # Wrong on purpose: the wrap rule runs before the vowel rule, so a becomes z and z becomes a.
    out = []
    for ch in s:
        pos = ord(ch) - ord('a')
        if ch == 'a':
            out.append('z')
        elif ch == 'z':
            out.append('a')
        elif ch in 'aeiou':
            out.append(chr((pos + 1) % 26 + ord('a')))
        else:
            out.append(chr((pos - 1) % 26 + ord('a')))
    return ''.join(out)
