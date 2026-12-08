def read_slanted(encoded_text: str, rows: int) -> str:
    # Wrong on purpose: reads every diagonal but keeps the unused spaces at the end.
    cols = len(encoded_text) // rows
    out = []
    for start in range(cols):
        r, c = 0, start
        while r < rows and c < cols:
            out.append(encoded_text[r * cols + c])
            r += 1
            c += 1
    return "".join(out)
