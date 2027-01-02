def smallest_after_color_swaps(s: str, colors: str) -> str:
    black, white = [], []
    for c in s:
        if colors[ord(c) - ord('a')] == 'B':
            black.append(c)
        else:
            white.append(c)
    out = []
    i = j = 0
    while i < len(black) or j < len(white):
        if j == len(white) or (i < len(black) and black[i] < white[j]):
            letter = black[i]
            i += 1
        else:
            letter = white[j]
            j += 1
        out.append(letter)
    return ''.join(out)
