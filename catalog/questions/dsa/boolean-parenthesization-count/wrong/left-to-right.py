def count_true(exp: str) -> int:
    # Wrong on purpose: evaluate the expression left to right, the way it is written, and count that one result.
    result = exp[0] == 'T'
    for k in range(1, len(exp), 2):
        b = exp[k + 1] == 'T'
        op = exp[k]
        if op == '&':
            result = result and b
        elif op == '|':
            result = result or b
        else:
            result = result != b
    return 1 if result else 0
