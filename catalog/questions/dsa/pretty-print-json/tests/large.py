# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_mixed(rng):
    # Random nested objects and lists, about 1900 characters long.
    text = '{'
    stack = ['}']
    while len(text) < 1900:
        r = rng.int(0, 9)
        if r < 3 and len(stack) > 1:
            text += stack.pop()
            continue
        if text[-1] not in '{[':
            text += ','
        if r < 6 and len(stack) < 40:
            opener = '{' if rng.int(0, 1) == 0 else '['
            text += opener
            stack.append('}' if opener == '{' else ']')
        else:
            text += str(rng.int(0, 999))
    while stack:
        text += stack.pop()
    return {'text': text}


def deep_nest(rng):
    # 1000 nested lists, 2000 characters: the innermost line is indented nearly 4000 spaces.
    return {'text': '[' * 1000 + ']' * 1000}


def wide_object(rng):
    # One object with 250 unique keys and random single-digit values.
    items = ['k' + str(i) + ':' + str(rng.int(0, 9)) for i in range(250)]
    return {'text': '{' + ','.join(items) + '}'}
