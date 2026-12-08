def smallest_after_color_swaps(s: str, colors: str) -> str:
    black = [c for c in s if colors[ord(c) - 97] == 'B']
    white = [c for c in s if colors[ord(c) - 97] == 'W']
    out = []
    i = j = 0
    while i < len(black) and j < len(white):
        if black[i] < white[j]:
            out.append(black[i])
            i += 1
        else:
            out.append(white[j])
            j += 1
    out.extend(black[i:])
    out.extend(white[j:])
    return ''.join(out)
