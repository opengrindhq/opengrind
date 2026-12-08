LETTERS = 'abcdefghijklmnopqrstuvwxyz'
OPS = '+-*/'


def long_chain(rng):
    # Letters and operators alternate with no brackets at all: no redundant pair.
    return {'s': ''.join(LETTERS[i % 26] + OPS[i % 4] for i in range(4999)) + LETTERS[4999 % 26]}


def nested_redundant(rng):
    # 4,998 pairs of brackets around one sum: every pair but the innermost is redundant.
    return {'s': '(' * 4998 + 'a+b' + ')' * 4998}


def random_expression(rng):
    # Random binary tree over 2,500 letters: each merge gets an operator and sometimes a pair of brackets.
    parts = [LETTERS[rng.int(0, 25)] for _ in range(2500)]
    while len(parts) > 1:
        i = rng.int(0, len(parts) - 2)
        left = parts.pop(i)
        right = parts.pop(i)
        expr = left + OPS[rng.int(0, 3)] + right
        if rng.int(0, 2) == 0:
            expr = '(' + expr + ')'
        parts.insert(i, expr)
    return {'s': parts[0]}
