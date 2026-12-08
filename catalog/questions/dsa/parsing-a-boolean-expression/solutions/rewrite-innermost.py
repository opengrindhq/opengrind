import re

# A group whose arguments are only t, f and commas: that is always an innermost group.
INNERMOST = re.compile(r"([&|!])\(([tf,]*)\)")


def parse_bool_expr(expression: str) -> bool:
    s = expression
    while len(s) > 1:
        def evaluate(match: re.Match) -> str:
            op, args = match.group(1), match.group(2).split(",")
            values = [arg == "t" for arg in args]
            if op == "!":
                result = not values[0]
            elif op == "&":
                result = all(values)
            else:
                result = any(values)
            return "t" if result else "f"
        s = INNERMOST.sub(evaluate, s)
    return s == "t"
