def evaluate(expression: str) -> int:
    tokens = expression.replace("(", " ( ").replace(")", " ) ").split()
    pos = 0

    def lookup(name, scopes):
        for scope in reversed(scopes):
            if name in scope:
                return scope[name]
        return 0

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
            while tokens[pos][0].isalpha() and tokens[pos + 1] != ")":
                name = tokens[pos]
                pos += 1
                scope[name] = parse(inner)
            value = parse(inner)
            pos += 1
            return value
        left = parse(scopes)
        right = parse(scopes)
        pos += 1
        return left + right if op == "add" else left * right

    return parse([])
