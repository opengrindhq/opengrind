def parse_bool_expr(expression: str) -> bool:
    # Wrong on purpose: the arguments are split at every comma, including commas inside nested groups.
    if expression == "t":
        return True
    if expression == "f":
        return False
    op, inner = expression[0], expression[2:-1]
    parts = inner.split(",")
    if op == "!":
        return not parse_bool_expr(parts[0])
    values = [parse_bool_expr(part) for part in parts]
    return all(values) if op == "&" else any(values)
