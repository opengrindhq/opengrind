def shortest_route(moves: str) -> str:
    x = y = 0
    for i, m in enumerate(moves):
        if m == 'E':
            x += 1
        elif m == 'W':
            x -= 1
        elif m == 'N':
            y += 1
        else:
            y -= 1
    out = ''
    for letter, steps in (('E', x), ('N', y), ('S', -y), ('W', -x)):
        need = max(steps, 0)
        out += letter * need
    return out
