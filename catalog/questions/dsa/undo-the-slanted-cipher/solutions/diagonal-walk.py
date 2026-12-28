def read_slanted(encoded_text: str, rows: int) -> str:
    cols = len(encoded_text) // rows
    out = []
    for start in range(cols):
        row, col = 0, start
        while row < rows and col < cols:
            position = row * cols + col
            out.append(encoded_text[position])
            row += 1
            col += 1
    return "".join(out).rstrip(" ")
