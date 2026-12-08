# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The calls and inputs are built here so the class is driven the way a caller would drive it.

N = 100_000


def build_calls(text, delim):
    pieces = text.count(delim) + 1
    calls = ['SplitIterator']
    inputs = [[text, delim]]
    for _ in range(pieces):
        calls += ['has_next', 'next']
        inputs += [[], []]
    calls.append('has_next')
    inputs.append([])
    return {'calls': calls, 'inputs': inputs}


def random_text(rng):
    # About half the characters are delimiters, so the calls list reaches the size limit too.
    letters = 'abcdefghijklmnopqrstuvwxyz'
    chars = []
    for _ in range(N):
        if rng.int(0, 1) == 0:
            chars.append(',')
        else:
            chars.append(letters[rng.int(0, 25)])
    return build_calls(''.join(chars), ',')


def alternating_text(rng):
    # 50,000 pieces of one letter each, plus a final empty piece.
    return build_calls('a;' * 50_000, ';')
