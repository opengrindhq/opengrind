BLANKS = ' \t\r\n'
SHAPE = [['{'], ['"status"'], [':'], ['"success"', '"failed"'], ['}']]


def count_deployments(entries: list[str]) -> list[int]:
    counts = [0, 0, 0]
    for entry in entries:
        rest = entry
        word = ''
        read = 0
        for options in SHAPE:
            rest = rest.lstrip(BLANKS)
            piece = ''
            for option in options:
                if rest.startswith(option):
                    piece = option
            if piece == '':
                break
            rest = rest[len(piece):]
            read += 1
            if len(options) > 1:
                word = piece
        if read < len(SHAPE) or rest.lstrip(BLANKS) != '':
            counts[2] += 1
        elif word == '"success"':
            counts[0] += 1
        else:
            counts[1] += 1
    return counts
