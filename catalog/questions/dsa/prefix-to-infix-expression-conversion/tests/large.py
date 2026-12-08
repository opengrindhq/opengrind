# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

LETTERS = 'abcdefghijklmnopqrstuvwxyz'
OPERATORS = '+-*/'
OPS = 49999
OPERANDS = 50000


def random_tree(rng):
    # Random valid prefix expression: an operator is placed only while it can still get two operands later.
    ops_left = OPS
    operands_left = OPERANDS
    out = []
    while ops_left + operands_left > 0:
        open_slots = operands_left - ops_left
        if ops_left > 0 and (open_slots == 1 or rng.int(0, 1) == 1):
            out.append(OPERATORS[rng.int(0, 3)])
            ops_left -= 1
        else:
            out.append(LETTERS[rng.int(0, 25)])
            operands_left -= 1
    return {'expression': ''.join(out)}


def left_chain(rng):
    # Every operator first, then every operand: each operator takes the one before it as its left side.
    ops = [OPERATORS[rng.int(0, 3)] for _ in range(OPS)]
    letters = [LETTERS[rng.int(0, 25)] for _ in range(OPERANDS)]
    return {'expression': ''.join(ops) + ''.join(letters)}


def right_chain(rng):
    # Operator, letter, operator, letter, ... then one last letter: each operator nests on the right.
    out = []
    for _ in range(OPS):
        out.append(OPERATORS[rng.int(0, 3)])
        out.append(LETTERS[rng.int(0, 25)])
    out.append(LETTERS[rng.int(0, 25)])
    return {'expression': ''.join(out)}
