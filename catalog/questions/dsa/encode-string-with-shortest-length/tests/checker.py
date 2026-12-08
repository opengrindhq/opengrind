def decode(text):
    pos = 0

    def parse():
        nonlocal pos
        out = []
        while pos < len(text) and text[pos] != ']':
            if text[pos].isdigit():
                start = pos
                while pos < len(text) and text[pos].isdigit():
                    pos += 1
                count = int(text[start:pos])
                if pos >= len(text) or text[pos] != '[':
                    raise ValueError('expected [')
                pos += 1
                inner = parse()
                if pos >= len(text) or text[pos] != ']':
                    raise ValueError('expected ]')
                pos += 1
                out.append(inner * count)
            elif 'a' <= text[pos] <= 'z':
                out.append(text[pos])
                pos += 1
            else:
                raise ValueError('bad character')
        return ''.join(out)

    result = parse()
    if pos != len(text):
        raise ValueError('unbalanced')
    return result


def check(args, expected, actual):
    if not isinstance(actual, str):
        return False
    try:
        decoded = decode(actual)
    except ValueError:
        return False
    if decoded != args['s']:
        return False
    if isinstance(expected, str):
        return len(actual) == len(expected)
    return True
