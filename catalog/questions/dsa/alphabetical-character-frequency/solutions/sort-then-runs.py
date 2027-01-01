def char_counts(s: str) -> list[str]:
    ordered = sorted(s)  # every character of s, lowest code first
    out = []
    start = 0
    while start < len(ordered):
        c = ordered[start]
        end = start
        while end < len(ordered) and ordered[end] == c:
            end += 1
        length = end - start
        if c != ' ':
            out.append(f'{c} {length}')
        start = end
    return out
