def camel_match(queries: list[str], pattern: str) -> list[bool]:
    # Wrong on purpose: only checks that the pattern's letters appear in order, and never looks at extra capitals.
    answer = []
    for query in queries:
        j = 0
        for ch in query:
            if j < len(pattern) and ch == pattern[j]:
                j += 1
        answer.append(j == len(pattern))
    return answer
