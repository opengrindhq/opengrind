def evaluate(expression: str) -> int:
    tokens = expression.replace("(", " ( ").replace(")", " ) ").split()
    pos = 0

    # Checks the newest table first, so the nearest let wins.
    def lookup(name, scopes):
        for table in reversed(scopes):
            if name in table:
                return table[name]
        return 0

    # Reads exactly one expression, starting at pos, and returns its value.
    def parse(scopes):
        nonlocal pos
        token = tokens[pos]
        pos += 1
        if token != "(":
            if token[0].isalpha():
                return lookup(token, scopes)
            return int(token)
        op = tokens[pos]
        pos += 1
        if op == "let":
            scope = {}
            inner = scopes + [scope]
            # A name followed by something other than the closing parenthesis starts a pair.
            # A name followed by something other than the closing parenthesis starts a pair.
            while tokens[pos][0].isalpha() and tokens[pos + 1] != ")":
                name = tokens[pos]
                pos += 1
                scope[name] = parse(inner)
            body = parse(inner)
            pos += 1
            return body
        left = parse(scopes)
        right = parse(scopes)
        result = left + right if op == "add" else left * right
        pos += 1
        return result

    return parse([])
