def diff_ways_to_compute(expression: str) -> list[int]:
    if expression.isdigit():
        return [int(expression)]
    results = []
    for i, ch in enumerate(expression):
        if ch in "+-*":
            # The operator at i is the last one performed, so both sides are worked out on their own.
            for a in diff_ways_to_compute(expression[:i]):
                for b in diff_ways_to_compute(expression[i + 1:]):
                    if ch == "+":
                        results.append(a + b)
                    elif ch == "-":
                        results.append(a - b)
                    else:
                        results.append(a * b)
    return results
