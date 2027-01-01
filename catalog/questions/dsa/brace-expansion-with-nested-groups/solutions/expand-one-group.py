def expand_braces(expression: str) -> list[str]:
    words = set()

    def expand(current):
        close = current.find("}")
        if close == -1:
            words.add(current)
            return
        # The nearest opening brace before the first closing one: nothing is nested between them.
        start = current.rindex("{", 0, close)
        options = current[start + 1:close].split(",")
        for option in options:
            expand(current[:start] + option + current[close + 1:])

    expand(expression)
    return sorted(words)
