def sort_alternating(s: str) -> str:
    lower = sorted(c for c in s if 'a' <= c <= 'z')
    upper = sorted(c for c in s if 'A' <= c <= 'Z')
    out = []
    i = 0
    while i < len(lower) and i < len(upper):
        out.append(lower[i])
        out.append(upper[i])
        i += 1
    out.extend(lower[i:])
    out.extend(upper[i:])
    return ''.join(out)
