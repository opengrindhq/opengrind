def similar_rgb(color: str) -> str:
    out = '#'
    for i in range(1, 7, 2):
        pair = color[i:i + 2]
        v = int(pair, 16)
        gaps = []
        best = 0
        for d in range(16):
            gap = abs(v - d * 17)
            gaps.append(gap)
            if gap < gaps[best]:
                best = d
        tidy = format(best * 17, '02X')
        out += tidy
    return out
