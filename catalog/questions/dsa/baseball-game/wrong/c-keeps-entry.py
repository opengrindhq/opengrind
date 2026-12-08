def cal_points(operations: list[str]) -> int:
    # Wrong on purpose: C takes the score off the total but leaves it in the record.
    scores = []
    total = 0
    for op in operations:
        if op == "C":
            total -= scores[-1]
            continue
        if op == "D":
            value = 2 * scores[-1]
        elif op == "+":
            value = scores[-1] + scores[-2]
        else:
            value = int(op)
        scores.append(value)
        total += value
    return total
