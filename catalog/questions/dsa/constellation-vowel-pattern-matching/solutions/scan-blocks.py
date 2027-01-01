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
        top = universe[0][c]
        if top == '#':
            if current:
                groups.append(''.join(current))
                current = []
            c += 1
        else:
            last = c + 2
            key = '/'.join(''.join(universe[r][c:last + 1]) for r in range(3))
            current.append(letters[key])
            c = last + 1
    if current:
        groups.append(''.join(current))
    answer = '#'.join(groups)
    return answer
