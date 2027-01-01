def vowel_galaxies(universe):
    # Wrong on purpose: moves on one column after every vowel, so it also matches shapes made of two vowels' halves.
    letters = {
        '.*./***/*.*': 'A',
        '***/**./***': 'E',
        '***/.*./***': 'I',
        '***/*.*/***': 'O',
        '*.*/*.*/***': 'U',
    }
    groups = []
    current = []
    for c in range(len(universe[0])):
        if universe[0][c] == '#':
            if current:
                groups.append(''.join(current))
                current = []
        else:
            last = c + 2
            key = '/'.join(''.join(universe[r][c:last + 1]) for r in range(3))
            letter = letters.get(key, '')
            if letter:
                current.append(letter)
    if current:
        groups.append(''.join(current))
    return '#'.join(groups)
