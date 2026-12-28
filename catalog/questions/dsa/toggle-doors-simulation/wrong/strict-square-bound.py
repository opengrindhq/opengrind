def toggle_doors(n: int) -> str:
    # Wrong on purpose: stops before the last square when n is itself a square.
    doors = ['0'] * n
    i = 1
    square = 1
    while square < n:
        doors[square - 1] = '1'
        i += 1
        square = i * i
    return ''.join(doors)
