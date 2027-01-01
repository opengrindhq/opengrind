def expand_braces(expression: str) -> list[str]:
    pos = 0

    def parse_union():
        nonlocal pos
        options = set(parse_product())
        while pos < len(expression) and expression[pos] == ",":
            pos += 1
            options |= parse_product()
        return options

    def parse_product():
        nonlocal pos
        words = {""}
        while pos < len(expression) and expression[pos] not in ",}":
            if expression[pos] == "{":
                pos += 1
                atom = parse_union()
                pos += 1  # the closing brace
            else:
                atom = {expression[pos]}
                pos += 1
            joined = {a + b for a in words for b in atom}
            words = joined
        return words

    return sorted(parse_union())
