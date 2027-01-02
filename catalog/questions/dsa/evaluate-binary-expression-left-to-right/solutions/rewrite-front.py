def evaluate_binary_expression(s):
    if s is None:
        return -1
    while len(s) >= 3:
        left = int(s[0])
        op = s[1]
        bit = int(s[2])
        if op == 'A':
            value = left & bit
        elif op == 'B':
            value = left | bit
        else:
            value = left ^ bit
        rest = s[3:]
        s = str(value) + rest
    return int(s[0])
