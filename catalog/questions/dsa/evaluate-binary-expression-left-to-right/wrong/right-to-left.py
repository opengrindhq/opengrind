def evaluate_binary_expression(s):
    # Wrong on purpose: folds from the right end instead of the left.
    if s is None:
        return -1
    result = int(s[-1])
    for i in range(len(s) - 3, -1, -2):
        bit = int(s[i])
        op = s[i + 1]
        if op == 'A':
            result = bit & result
        elif op == 'B':
            result = bit | result
        else:
            result = bit ^ result
    return result
