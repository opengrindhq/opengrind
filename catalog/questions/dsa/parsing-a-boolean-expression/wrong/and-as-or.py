def parse_bool_expr(expression: str) -> bool:
    # Wrong on purpose: an AND group is answered like an OR group.
    if len(expression) == 1:
        return expression == "t"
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
            else:
                result = any(values)
            if not groups:
                return result
            groups[-1][1].append(result)
    return False
