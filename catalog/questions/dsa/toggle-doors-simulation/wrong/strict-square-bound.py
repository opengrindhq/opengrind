def toggle_doors(n: int) -> str:
    # Wrong on purpose: stops before the last square when n is itself a square.
    doors = ['0'] * n
    i = 1
    while i * i < n:
        doors[i * i - 1] = '1'
        i += 1
    return ''.join(doors)
