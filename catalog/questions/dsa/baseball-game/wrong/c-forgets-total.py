def cal_points(operations: list[str]) -> int:
    # Wrong on purpose: C removes the score from the record but not from the total.
    scores = []
    total = 0
    for op in operations:
        if op == "C":
            scores.pop()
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
