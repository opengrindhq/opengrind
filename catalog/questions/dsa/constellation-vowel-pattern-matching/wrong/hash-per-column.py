def vowel_galaxies(universe):
    # Wrong on purpose: writes a '#' for every divider column, so a wide gap prints many.
    letters = {
        '.*./***/*.*': 'A',
        '***/**./***': 'E',
        '***/.*./***': 'I',
        '***/*.*/***': 'O',
        '*.*/*.*/***': 'U',
    }
    out = []
    n = len(universe[0])
    c = 0
    while c < n:
        if universe[0][c] == '#':
            out.append('#')
            c += 1
        else:
            key = '/'.join(''.join(universe[r][c:c + 3]) for r in range(3))
            out.append(letters[key])
            c += 3
    return ''.join(out)
