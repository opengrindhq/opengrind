def vowel_galaxies(universe: list[list[str]]) -> str:
    letters = {
        '.*./***/*.*': 'A',
        '***/**./***': 'E',
        '***/.*./***': 'I',
        '***/*.*/***': 'O',
        '*.*/*.*/***': 'U',
    }
    rest = [row[:] for row in universe]
    answer = ''
    gap = False
    while rest[0]:
        width = 1 if rest[0][0] == '#' else 3
        piece = [row[:width] for row in rest]
        rest = [row[width:] for row in rest]
        if width == 1:
            gap = True
        else:
            if gap and answer:
                answer += '#'
            gap = False
            key = '/'.join(''.join(row) for row in piece)
            answer += letters[key]
    return answer
