def parse_bool_expr(expression: str) -> bool:
    if len(expression) == 1:
        return expression == "t"
    # Each open group keeps its operator and the values finished so far inside it.
    groups = []
    for ch in expression:
        if ch in "&|!":
            groups.append([ch, []])
        elif ch in "tf":
            groups[-1][1].append(ch == "t")
        elif ch == ")":
            op, values = groups.pop()
            if op == "!":
                result = not values[0]
            elif op == "&":
                result = all(values)
            else:
                result = any(values)
            if not groups:
                return result
            groups[-1][1].append(result)
    return False
