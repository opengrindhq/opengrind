def evaluate_binary_expression(s):
    if s is None:
        return -1
    result = int(s[0])
    for i in range(1, len(s), 2):
        bit = int(s[i + 1])
        op = s[i]
        if op == 'A':
            result = result & bit
        elif op == 'B':
            result = result | bit
        else:
            result = result ^ bit
    return result
