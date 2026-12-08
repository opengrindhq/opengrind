"""Many placements can tie for the smallest value, and any of them is right. An answer is accepted when it is the
expression with one pair of parentheses added (the left one before the plus sign, the right one after it) and
its value is the smallest any placement gives. Digits outside the parentheses multiply; the sum inside adds."""


def _value(outer_left, inner_a, inner_b, outer_right):
    left = int(outer_left) if outer_left else 1
    right = int(outer_right) if outer_right else 1
    return left * (int(inner_a) + int(inner_b)) * right


def _smallest(expression):
    plus = expression.index("+")
    a, b = expression[:plus], expression[plus + 1:]
    return min(_value(a[:i], a[i:], b[:j], b[j:]) for i in range(len(a)) for j in range(1, len(b) + 1))


def check(args, expected, actual):
    expression = args["expression"]
    if type(actual) is not str or actual.count("(") != 1 or actual.count(")") != 1:
        return False
    if actual.replace("(", "").replace(")", "") != expression:
        return False
    open_at, close_at = actual.index("("), actual.index(")")
    if open_at > close_at:
        return False
    inside = actual[open_at + 1:close_at]
    if inside.count("+") != 1:
        return False
    inner_a, inner_b = inside.split("+")
    value = _value(actual[:open_at], inner_a, inner_b, actual[close_at + 1:])
    return value == _smallest(expression)
