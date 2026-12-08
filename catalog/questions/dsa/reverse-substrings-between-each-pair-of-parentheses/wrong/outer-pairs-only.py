def reverse_parentheses(s: str) -> str:
    # Wrong on purpose: reverses only the outermost pairs, so the pairs inside keep their order.
    result, segment, depth = [], [], 0
    for ch in s:
        if ch == "(":
            depth += 1
        elif ch == ")":
            depth -= 1
            if depth == 0:
                result.append("".join(segment)[::-1])
                segment = []
        elif depth == 0:
            result.append(ch)
        else:
            segment.append(ch)
    return "".join(result)
