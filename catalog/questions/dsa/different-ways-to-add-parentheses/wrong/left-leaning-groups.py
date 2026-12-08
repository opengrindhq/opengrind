def diff_ways_to_compute(expression: str) -> list[int]:
    # Wrong on purpose: only splits where the right side of the operator is one number, so groups build from the left.
    if expression.isdigit():
        return [int(expression)]
    results = []
    for i, ch in enumerate(expression):
        if ch in "+-*" and expression[i + 1:].isdigit():
            b = int(expression[i + 1:])
            for a in diff_ways_to_compute(expression[:i]):
                if ch == "+":
                    results.append(a + b)
                elif ch == "-":
                    results.append(a - b)
                else:
                    results.append(a * b)
    return results
