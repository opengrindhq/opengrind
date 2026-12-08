def smallest_parenthesized_sum(expression: str) -> str:
    # Wrong on purpose: judges each placement by its inner sum alone, ignoring the digits outside.
    plus = expression.index("+")
    left, right = expression[:plus], expression[plus + 1:]
    best_sum, best_text = None, ""
    for i in range(len(left)):
        for j in range(1, len(right) + 1):
            inner = int(left[i:]) + int(right[:j])
            if best_sum is None or inner < best_sum:
                best_sum = inner
                best_text = left[:i] + "(" + left[i:] + "+" + right[:j] + ")" + right[j:]
    return best_text
