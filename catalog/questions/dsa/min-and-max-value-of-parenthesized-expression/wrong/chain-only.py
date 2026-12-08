def min_and_max(exp: str) -> list[int]:
    # Wrong on purpose: only ever splits off the last operand, so every group starts at the first digit.
    low = high = int(exp[0])
    for k in range(1, len(exp), 2):
        op, d = exp[k], int(exp[k + 1])
        results = [low + d, high + d] if op == '+' else [low * d, high * d]
        low, high = min(results), max(results)
    return [low, high]
