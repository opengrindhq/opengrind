def similar_rgb(color: str) -> str:
    # Wrong on purpose: rounds each channel down to the repeated digit below it.
    out = '#'
    for i in range(1, 7, 2):
        v = int(color[i:i + 2], 16)
        out += format(v // 17 * 17, '02X')
    return out
