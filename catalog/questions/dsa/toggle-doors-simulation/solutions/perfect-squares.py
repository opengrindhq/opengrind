def toggle_doors(n: int) -> str:
    # Only the doors numbered 1 * 1, 2 * 2, 3 * 3 and so on end open.
    doors = ['0'] * n
    i = 1
    square = 1
    while square <= n:
        doors[square - 1] = '1'
        i += 1
        square = i * i
    return ''.join(doors)
