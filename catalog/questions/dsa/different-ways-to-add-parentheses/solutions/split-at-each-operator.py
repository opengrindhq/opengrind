def diff_ways_to_compute(expression: str) -> list[int]:
    if expression.isdigit():
        return [int(expression)]
    results = []
    for i, ch in enumerate(expression):
        if ch in "+-*":
            # The operator at i is the last one performed, so both sides are worked out on their own.
            lefts = diff_ways_to_compute(expression[:i])
            rights = diff_ways_to_compute(expression[i + 1:])
            for a in lefts:
                for b in rights:
                    if ch == "+":
                        value = a + b
                    elif ch == "-":
                        value = a - b
                    else:
                        value = a * b
                    results.append(value)
    return results
