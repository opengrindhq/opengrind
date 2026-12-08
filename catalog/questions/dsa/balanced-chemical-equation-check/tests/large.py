def _equation(rng, count, elements, extra):
    left = []
    right = []
    for element in elements:
        amounts = [rng.int(1, 5000) for _ in range(count)]
        left += [str(a) + element for a in amounts]
        pairs = [amounts[2 * i] + amounts[2 * i + 1] for i in range(count // 2)]
        if count % 2 == 1:
            pairs.append(amounts[-1])
        right += [element + str(p) for p in pairs]
    if extra:
        right.append('C1')
    rng.shuffle(left)
    rng.shuffle(right)
    return ' + '.join(left) + ' = ' + ' + '.join(right)


def balanced_large(rng):
    return {'equation': _equation(rng, 2000, ['H', 'O'], False)}


def off_by_one_large(rng):
    return {'equation': _equation(rng, 2000, ['H', 'O'], True)}


def three_element_large(rng):
    return {'equation': _equation(rng, 1500, ['C', 'H', 'O'], False)}
