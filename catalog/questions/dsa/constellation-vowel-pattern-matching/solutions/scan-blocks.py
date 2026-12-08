def vowel_galaxies(universe: list[list[str]]) -> str:
    letters = {
        '.*./***/*.*': 'A',
        '***/**./***': 'E',
        '***/.*./***': 'I',
        '***/*.*/***': 'O',
        '*.*/*.*/***': 'U',
    }
    n = len(universe[0])
    groups = []
    current = []
    c = 0
    while c < n:
        if universe[0][c] == '#':
            if current:
                groups.append(''.join(current))
                current = []
            c += 1
        else:
            key = '/'.join(''.join(universe[r][c:c + 3]) for r in range(3))
            current.append(letters[key])
            c += 3
    if current:
        groups.append(''.join(current))
    return '#'.join(groups)
