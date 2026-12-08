# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Lengths are 99,999 characters: the longest valid postfix expression (odd length) within the limit of 100,000.


def random_expr(rng):
    letters = 'abcdefghijklmnopqrstuvwxyz'
    ops = '+-*/'
    out = []
    depth = 0
    operands = 50000
    operators = 49999
    while operands > 0 or operators > 0:
        if operands > 0 and (depth < 2 or operators == 0 or rng.int(0, 1) == 0):
            out.append(letters[rng.int(0, 25)])
            operands -= 1
            depth += 1
        else:
            out.append(ops[rng.int(0, 3)])
            operators -= 1
            depth -= 1
    return {'expr': ''.join(out)}


def left_chain(rng):
    # Every operator joins the answer so far with a fresh letter: the longest copying case.
    letters = 'abcdefghijklmnopqrstuvwxyz'
    ops = '+-*/'
    out = [letters[rng.int(0, 25)], letters[rng.int(0, 25)], ops[rng.int(0, 3)]]
    for _ in range(49998):
        out.append(letters[rng.int(0, 25)])
        out.append(ops[rng.int(0, 3)])
    return {'expr': ''.join(out)}


def right_chain(rng):
    # All letters first, then all operators: a deep chain on the right.
    letters = 'abcdefghijklmnopqrstuvwxyz'
    ops = '+-*/'
    out = [letters[rng.int(0, 25)] for _ in range(50000)]
    out += [ops[rng.int(0, 3)] for _ in range(49999)]
    return {'expr': ''.join(out)}
