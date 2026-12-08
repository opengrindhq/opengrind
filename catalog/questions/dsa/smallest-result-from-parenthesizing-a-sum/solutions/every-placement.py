def smallest_parenthesized_sum(expression: str) -> str:
    plus = expression.index("+")
    left, right = expression[:plus], expression[plus + 1:]
    best_value, best_text = None, ""
    for i in range(len(left)):
        for j in range(1, len(right) + 1):
            outer_left = int(left[:i]) if i > 0 else 1
            outer_right = int(right[j:]) if j < len(right) else 1
            value = outer_left * (int(left[i:]) + int(right[:j])) * outer_right
            if best_value is None or value < best_value:
                best_value = value
                best_text = left[:i] + "(" + left[i:] + "+" + right[:j] + ")" + right[j:]
    return best_text
