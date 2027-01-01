def expand_braces(expression: str) -> list[str]:
    # Wrong on purpose: keeps a list, so a word that comes out of two alternatives is written twice.
    pos = 0

    def parse_union():
        nonlocal pos
        options = parse_product()
        while pos < len(expression) and expression[pos] == ",":
            pos += 1
            more = parse_product()
            options = options + more
        return options

    def parse_product():
        nonlocal pos
        words = [""]
        while pos < len(expression) and expression[pos] not in ",}":
            if expression[pos] == "{":
                pos += 1
                atom = parse_union()
                pos += 1
            else:
                atom = [expression[pos]]
                pos += 1
            words = [a + b for a in words for b in atom]
        return words

    return sorted(parse_union())
