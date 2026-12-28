def toggle_doors(n: int) -> str:
    # '0' is closed and '1' is open. Door d sits at position d - 1.
    doors = ['0'] * n
    for person in range(1, n + 1):
        for door in range(person, n + 1, person):
            doors[door - 1] = '0' if doors[door - 1] == '1' else '1'
    return ''.join(doors)
