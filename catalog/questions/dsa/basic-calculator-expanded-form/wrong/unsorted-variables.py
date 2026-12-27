def expand_expression(expression: str, evalvars: list[str], evalints: list[int]) -> list[str]:
    # Wrong on purpose: a term keeps its variables in the order they were multiplied, so b * a and a * b stay apart.
    def multiply(left, right):
        merged = {}
        for left_vars, left_coef in left.items():
            for right_vars, right_coef in right.items():
                key = left_vars + right_vars
                coef = left_coef * right_coef
                merged[key] = merged.get(key, 0) + coef
        return merged

    tokens = expression.split(" ")
    pos = 0
    known = dict(zip(evalvars, evalints))

    def factor():
        nonlocal pos
        token = tokens[pos]
        pos += 1
        if token == "(":
            inner = expr()
            pos += 1
            return inner
        if token[0].isdigit():
            return {(): int(token)}
        if token in known:
            return {(): known[token]}
        return {(token,): 1}

    def term():
        nonlocal pos
        product = factor()
        while pos < len(tokens) and tokens[pos] == "*":
            pos += 1
            multiplier = factor()
            combined = multiply(product, multiplier)
            product = combined
        return product

    def expr():
        nonlocal pos
        total = term()
        while pos < len(tokens) and tokens[pos] in ("+", "-"):
            sign = 1 if tokens[pos] == "+" else -1
            pos += 1
            addend = term()
            for key, coef in addend.items():
                total[key] = total.get(key, 0) + sign * coef
        return total

    expanded = expr()
    keys = [key for key, coef in expanded.items() if coef != 0]
    keys.sort(key=lambda key: (-len(key), key))
    terms = ["*".join([str(expanded[key])] + list(key)) for key in keys]
    return terms
