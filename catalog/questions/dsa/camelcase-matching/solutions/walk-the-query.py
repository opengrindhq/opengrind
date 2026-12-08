def camel_match(queries: list[str], pattern: str) -> list[bool]:
    def matches(query: str) -> bool:
        j = 0
        for ch in query:
            if j < len(pattern) and ch == pattern[j]:
                j += 1
            elif ch.isupper():
                # A capital letter the pattern cannot supply at this point rules the query out.
                return False
        return j == len(pattern)

    return [matches(query) for query in queries]
