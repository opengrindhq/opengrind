def min_and_max(exp: str) -> list[int]:
    # Wrong on purpose: only ever splits off the last operand, so every group starts at the first digit.
    low = high = int(exp[0])
    for k in range(1, len(exp), 2):
        end = k + 1
        op, digit = exp[k], int(exp[end])
        results = [low + digit, high + digit] if op == '+' else [low * digit, high * digit]
        low, high = min(results), max(results)
    return [low, high]
