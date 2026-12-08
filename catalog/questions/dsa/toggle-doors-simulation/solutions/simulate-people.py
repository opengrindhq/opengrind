def toggle_doors(n: int) -> str:
    doors = [False] * (n + 1)
    for person in range(1, n + 1):
        for door in range(person, n + 1, person):
            doors[door] = not doors[door]
    return ''.join('1' if doors[d] else '0' for d in range(1, n + 1))
