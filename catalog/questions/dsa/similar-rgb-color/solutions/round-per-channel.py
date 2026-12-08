def similar_rgb(color: str) -> str:
    out = '#'
    for i in range(1, 7, 2):
        v = int(color[i:i + 2], 16)
        k = (v + 8) // 17
        out += format(k * 17, '02X')
    return out
