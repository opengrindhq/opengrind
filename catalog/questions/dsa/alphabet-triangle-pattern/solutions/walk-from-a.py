def alphabet_triangle(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        skip = i - 1
        walked = skip + i
        letter = 'A'
        row = ''
        for step in range(walked):
            if step >= skip:
                row += letter
            letter = chr(ord(letter) + 1)
        rows.append(row)
    return rows
