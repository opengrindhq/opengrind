def camel_match(queries: list[str], pattern: str) -> list[bool]:
    # Wrong on purpose: only checks that the pattern's letters appear in order, and never looks at extra capitals.
    def matches(query: str) -> bool:
        j = 0
        for ch in query:
            if j < len(pattern) and ch == pattern[j]:
                j += 1
        return j == len(pattern)

    return [matches(query) for query in queries]
