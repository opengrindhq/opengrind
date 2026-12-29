def similar_rgb(color: str) -> str:
    out = '#'
    for i in range(1, 7, 2):
        pair = color[i:i + 2]
        v = int(pair, 16)
        raised = v + 8
        k = raised // 17
        near = k * 17
        tidy = format(near, '02X')
        out += tidy
    return out
