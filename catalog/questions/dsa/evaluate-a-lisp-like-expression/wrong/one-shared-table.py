def evaluate(expression: str) -> int:
    # Wrong on purpose: one table of names for the whole expression, so a let never gives its names back.
    tokens = expression.replace("(", " ( ").replace(")", " ) ").split()
    pos = 0
    env = {}

    def parse():
        nonlocal pos
        token = tokens[pos]
        pos += 1
        if token != "(":
            if token[0].isalpha():
                value = env[token]
                return value
            return int(token)
        op = tokens[pos]
        pos += 1
        if op == "let":
            while tokens[pos][0].isalpha() and tokens[pos + 1] != ")":
                name = tokens[pos]
                pos += 1
                bound = parse()
                written = env[name] = bound  # written: the value this let has just put in the table
            body = parse()
            pos += 1
            return body
        left = parse()
        right = parse()
        result = left + right if op == "add" else left * right
        pos += 1
        return result

    return parse()
