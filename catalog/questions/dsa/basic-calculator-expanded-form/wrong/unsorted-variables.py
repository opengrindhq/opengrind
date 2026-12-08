def expand_expression(expression: str, evalvars: list[str], evalints: list[int]) -> list[str]:
    # Wrong on purpose: a term keeps its variables in the order they were multiplied, so b * a and a * b stay apart.
    def multiply(left, right):
        product = {}
        for left_vars, left_coef in left.items():
            for right_vars, right_coef in right.items():
                key = left_vars + right_vars
                product[key] = product.get(key, 0) + left_coef * right_coef
        return product

    known = dict(zip(evalvars, evalints))
    tokens = expression.split(" ")
    pos = 0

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
        result = factor()
        while pos < len(tokens) and tokens[pos] == "*":
            pos += 1
            result = multiply(result, factor())
        return result

    def expr():
        nonlocal pos
        result = term()
        while pos < len(tokens) and tokens[pos] in ("+", "-"):
            sign = 1 if tokens[pos] == "+" else -1
            pos += 1
            for key, coef in term().items():
                result[key] = result.get(key, 0) + sign * coef
        return result

    total = expr()
    keys = [key for key, coef in total.items() if coef != 0]
    keys.sort(key=lambda key: (-len(key), key))
    return ["*".join([str(total[key])] + list(key)) for key in keys]
